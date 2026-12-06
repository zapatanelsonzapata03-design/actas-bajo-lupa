using System.Globalization;
using System.Text.RegularExpressions;
using AuditaActas.Aplicacion;
using AuditaActas.Dominio;
using Microsoft.Data.Sqlite;

namespace AuditaActas.Infraestructura;

/// <summary>
/// Credenciales en una base local separada de las actas: SQLite solo almacena
/// el hash PBKDF2 con sal, el rol y el estado de intentos de acceso.
/// No guarda claves en texto claro ni escribe credenciales en la bitácora.
/// </summary>
public sealed class UsuarioRepositorio : IDisposable
{
    private readonly SqliteConnection _conexion;
    private const int MaxIntentos = 5;
    private static readonly TimeSpan Bloqueo = TimeSpan.FromMinutes(15);

    public UsuarioRepositorio(string cadenaConexion)
    {
        _conexion = new SqliteConnection(cadenaConexion);
        _conexion.Open();
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS usuarios (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                usuario TEXT NOT NULL COLLATE NOCASE UNIQUE,
                clave_hash TEXT NOT NULL,
                rol TEXT NOT NULL CHECK(rol IN ('Operador', 'Auditor', 'Administrador')),
                intentos_fallidos INTEGER NOT NULL DEFAULT 0,
                bloqueo_hasta_utc TEXT
            );
            """;
        cmd.ExecuteNonQuery();
    }

    public static string RutaLocal()
    {
        var directorio = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AuditaActas");
        Directory.CreateDirectory(directorio);
        return Path.Combine(directorio, "usuarios.db");
    }

    public bool TieneUsuarios()
    {
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = "SELECT EXISTS(SELECT 1 FROM usuarios);";
        return Convert.ToInt64(cmd.ExecuteScalar(), CultureInfo.InvariantCulture) != 0;
    }

    /// <summary>Se ejecuta solo en el asistente de primera instalación.</summary>
    public bool CrearAdministradorInicial(string usuario, string clave)
    {
        ValidarUsuario(usuario);
        var hash = ClavesSeguras.CrearHash(clave);
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = """
            INSERT INTO usuarios (usuario, clave_hash, rol)
            SELECT $u, $h, 'Administrador'
            WHERE NOT EXISTS(SELECT 1 FROM usuarios);
            """;
        cmd.Parameters.AddWithValue("$u", usuario.Trim());
        cmd.Parameters.AddWithValue("$h", hash);
        return cmd.ExecuteNonQuery() == 1;
    }

    /// <summary>
    /// Requiere que la capa de presentación haya verificado una sesión de Administrador.
    /// No debe llamarse desde una pantalla abierta sin autenticar.
    /// </summary>
    public void CrearUsuario(SesionUsuario administrador, string usuario, string clave, RolUsuario rol)
    {
        if (administrador.Rol != RolUsuario.Administrador)
            throw new UnauthorizedAccessException("Solo un administrador autenticado puede crear usuarios.");
        ValidarUsuario(usuario);
        var hash = ClavesSeguras.CrearHash(clave);
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = "INSERT INTO usuarios (usuario, clave_hash, rol) VALUES ($u, $h, $r);";
        cmd.Parameters.AddWithValue("$u", usuario.Trim());
        cmd.Parameters.AddWithValue("$h", hash);
        cmd.Parameters.AddWithValue("$r", rol.ToString());
        cmd.ExecuteNonQuery();
    }

    public SesionUsuario? Autenticar(string usuario, string clave)
    {
        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrEmpty(clave))
            return null;

        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = """
            SELECT usuario, clave_hash, rol, intentos_fallidos, bloqueo_hasta_utc
            FROM usuarios WHERE usuario = $usuario;
            """;
        cmd.Parameters.AddWithValue("$usuario", usuario.Trim());
        string nombre, hash, rolTexto;
        int intentos;
        string? bloqueoTexto;
        using (var r = cmd.ExecuteReader())
        {
            if (!r.Read()) return null;
            nombre = r.GetString(0);
            hash = r.GetString(1);
            rolTexto = r.GetString(2);
            intentos = r.GetInt32(3);
            bloqueoTexto = r.IsDBNull(4) ? null : r.GetString(4);
        }

        var ahora = DateTimeOffset.UtcNow;
        if (bloqueoTexto != null &&
            DateTimeOffset.TryParse(bloqueoTexto, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out var hasta) &&
            ahora < hasta)
            return null;

        bool valido = ClavesSeguras.Verificar(clave, hash);
        if (valido && Enum.TryParse<RolUsuario>(rolTexto, false, out var rol) &&
            Enum.IsDefined(rol))
        {
            ActualizarIntentos(nombre, 0, null);
            return new SesionUsuario(nombre, rol);
        }

        intentos = Math.Min(intentos + 1, MaxIntentos);
        ActualizarIntentos(nombre, intentos,
            intentos >= MaxIntentos ? ahora.Add(Bloqueo).ToString("O", CultureInfo.InvariantCulture) : null);
        return null;
    }

    public bool CambiarClave(SesionUsuario sesion, string claveActual, string claveNueva)
    {
        if (sesion is null) throw new ArgumentNullException(nameof(sesion));
        // Autenticar verifica que la contraseña actual sea correcta.
        var reautenticado = Autenticar(sesion.NombreUsuario, claveActual);
        if (reautenticado is null || reautenticado.Rol != sesion.Rol) return false;

        string hashNuevo = ClavesSeguras.CrearHash(claveNueva);
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = """
            UPDATE usuarios SET clave_hash=$hash, intentos_fallidos=0, bloqueo_hasta_utc=NULL
            WHERE usuario=$usuario;
            """;
        cmd.Parameters.AddWithValue("$hash", hashNuevo);
        cmd.Parameters.AddWithValue("$usuario", sesion.NombreUsuario);
        return cmd.ExecuteNonQuery() == 1;
    }

    private void ActualizarIntentos(string usuario, int intentos, string? bloqueo)
    {
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = """
            UPDATE usuarios SET intentos_fallidos=$intentos, bloqueo_hasta_utc=$bloqueo
            WHERE usuario=$usuario;
            """;
        cmd.Parameters.AddWithValue("$intentos", intentos);
        cmd.Parameters.AddWithValue("$bloqueo", (object?)bloqueo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$usuario", usuario);
        cmd.ExecuteNonQuery();
    }

    private static void ValidarUsuario(string? usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario) ||
            !Regex.IsMatch(usuario.Trim(), "^[a-zA-Z0-9_.-]{3,32}$"))
            throw new ArgumentException(
                "El usuario debe tener de 3 a 32 caracteres: letras, números, punto, guion o guion bajo.");
    }

    public void Dispose() => _conexion.Dispose();
}
