using System.Security.Cryptography;
using AuditaActas.Dominio;

namespace AuditaActas.Aplicacion;

/// <summary>
/// Credenciales PBKDF2-HMAC-SHA256 con sal individual; no almacenar contraseñas recuperables.
/// Formato persistido: PBKDF2-SHA256$iteraciones$sal_base64$hash_base64.
/// </summary>
public static class ClavesSeguras
{
    public const int Iteraciones = 600_000;
    private const int LongitudSal = 32;
    private const int LongitudHash = 32;
    private const string Algoritmo = "PBKDF2-SHA256";

    public static string CrearHash(string clave)
    {
        ValidarNuevaClave(clave);
        byte[] sal = RandomNumberGenerator.GetBytes(LongitudSal);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, LongitudHash);
        return $"{Algoritmo}${Iteraciones}${Convert.ToBase64String(sal)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verificar(string? clave, string? hashAlmacenado)
    {
        if (string.IsNullOrEmpty(clave) || string.IsNullOrWhiteSpace(hashAlmacenado)) return false;
        var partes = hashAlmacenado.Split('$');
        if (partes.Length != 4 || partes[0] != Algoritmo ||
            !int.TryParse(partes[1], out int iteraciones) || iteraciones < 100_000 || iteraciones > 2_000_000)
            return false;
        try
        {
            byte[] sal = Convert.FromBase64String(partes[2]);
            byte[] hashEsperado = Convert.FromBase64String(partes[3]);
            if (sal.Length != LongitudSal || hashEsperado.Length != LongitudHash) return false;
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(clave, sal, iteraciones, HashAlgorithmName.SHA256, LongitudHash);
            return CryptographicOperations.FixedTimeEquals(actual, hashEsperado);
        }
        catch (FormatException) { return false; }
    }

    public static void ValidarNuevaClave(string? clave)
    {
        if (string.IsNullOrWhiteSpace(clave) || clave.Length < 12 || clave.Length > 128)
            throw new ArgumentException("La contraseña debe contener entre 12 y 128 caracteres.", nameof(clave));
    }
}

public sealed record SesionUsuario(string NombreUsuario, RolUsuario Rol);
