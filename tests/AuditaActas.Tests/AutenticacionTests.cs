using AuditaActas.Aplicacion;
using AuditaActas.Dominio;
using AuditaActas.Infraestructura;

namespace AuditaActas.Tests;

/// <summary>Verificaciones del login real; se usan bases SQLite en memoria.</summary>
public class AutenticacionTests
{
    private const string Clave = "UnaClaveSegura_2026!";

    [Fact]
    public void HashEsDistintoParaMismaClavePorSalAleatoria()
    {
        string primero = ClavesSeguras.CrearHash(Clave);
        string segundo = ClavesSeguras.CrearHash(Clave);
        Assert.NotEqual(primero, segundo);
        Assert.StartsWith("PBKDF2-SHA256$", primero);
        Assert.DoesNotContain(Clave, primero);
        Assert.True(ClavesSeguras.Verificar(Clave, primero));
        Assert.True(ClavesSeguras.Verificar(Clave, segundo));
        Assert.False(ClavesSeguras.Verificar("ClaveIncorrecta2026", primero));
    }

    [Theory]
    [InlineData("")]
    [InlineData("corta")]
    [InlineData("12345678901")]
    public void RechazaClavesDemasiadoCortas(string clave)
    {
        Assert.Throws<ArgumentException>(() => ClavesSeguras.CrearHash(clave));
    }

    [Fact]
    public void NoAutenticaHashesManipulados()
    {
        Assert.False(ClavesSeguras.Verificar(Clave, "PBKDF2-SHA256$0$AA==$AA=="));
        Assert.False(ClavesSeguras.Verificar(Clave, "dato-sin-formato"));
        Assert.False(ClavesSeguras.Verificar(Clave, null));
    }

    [Fact]
    public void RepositorioCreaAdministradorYAutenticaSinCambiarRol()
    {
        using var repo = new UsuarioRepositorio("Data Source=:memory:");
        Assert.False(repo.TieneUsuarios());
        Assert.True(repo.CrearAdministradorInicial("admin_proyecto", Clave));
        Assert.True(repo.TieneUsuarios());
        Assert.False(repo.CrearAdministradorInicial("otro_admin", Clave));
        Assert.Null(repo.Autenticar("admin_proyecto", "clave-incorrecta"));
        var sesion = repo.Autenticar("admin_proyecto", Clave);
        Assert.NotNull(sesion);
        Assert.Equal(RolUsuario.Administrador, sesion.Rol);
        Assert.Equal("admin_proyecto", sesion.NombreUsuario);
    }

    [Fact]
    public void AdministradorCreaAuditorYOperadorNoPuedeCrearUsuarios()
    {
        using var repo = new UsuarioRepositorio("Data Source=:memory:");
        Assert.True(repo.CrearAdministradorInicial("admin_proyecto", Clave));
        var admin = repo.Autenticar("admin_proyecto", Clave)!;
        repo.CrearUsuario(admin, "auditor1", "OtraClaveSegura2026!", RolUsuario.Auditor);

        var auditor = repo.Autenticar("auditor1", "OtraClaveSegura2026!");
        Assert.NotNull(auditor);
        Assert.Equal(RolUsuario.Auditor, auditor.Rol);
        Assert.Throws<UnauthorizedAccessException>(() =>
            repo.CrearUsuario(auditor, "operador1", Clave, RolUsuario.Operador));
    }

    [Fact]
    public void CincoIntentosIncorrectosBloqueanAccesoTemporal()
    {
        using var repo = new UsuarioRepositorio("Data Source=:memory:");
        Assert.True(repo.CrearAdministradorInicial("admin_proyecto", Clave));
        for (int i = 0; i < 5; i++)
            Assert.Null(repo.Autenticar("admin_proyecto", "ClaveIncorrecta"));

        Assert.Null(repo.Autenticar("admin_proyecto", Clave));
    }

    [Fact]
    public void CambioDeClaveRequiereClaveActualYRevocaClaveAnterior()
    {
        using var repo = new UsuarioRepositorio("Data Source=:memory:");
        Assert.True(repo.CrearAdministradorInicial("admin_proyecto", Clave));
        var admin = repo.Autenticar("admin_proyecto", Clave)!;
        Assert.False(repo.CambiarClave(admin, "Incorrecta", "ClaveNuevaSegura2026!"));
        Assert.True(repo.CambiarClave(admin, Clave, "ClaveNuevaSegura2026!"));
        Assert.Null(repo.Autenticar("admin_proyecto", Clave));
        Assert.NotNull(repo.Autenticar("admin_proyecto", "ClaveNuevaSegura2026!"));
    }
}
