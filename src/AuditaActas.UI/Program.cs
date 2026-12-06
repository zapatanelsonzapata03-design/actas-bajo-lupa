using AuditaActas.Infraestructura;

namespace AuditaActas.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            using var usuarios = new UsuarioRepositorio($"Data Source={UsuarioRepositorio.RutaLocal()}");
            using var login = new FormLogin(usuarios);
            if (login.ShowDialog() != DialogResult.OK || login.Sesion is null) return;

            Application.Run(new FormPrincipal(login.Sesion, usuarios));
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo iniciar el sistema de usuarios: " + ex.Message,
                "AuditaActas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
