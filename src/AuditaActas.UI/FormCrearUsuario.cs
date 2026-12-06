using AuditaActas.Aplicacion;
using AuditaActas.Dominio;
using AuditaActas.Infraestructura;

namespace AuditaActas.UI;

/// <summary>Alta de cuenta desde una sesión de administrador autenticado.</summary>
public sealed class FormCrearUsuario : Form
{
    private readonly UsuarioRepositorio _usuarios;
    private readonly SesionUsuario _admin;
    private readonly TextBox _nombre = new() { Width = 270, MaxLength = 32 };
    private readonly TextBox _clave = new() { Width = 270, MaxLength = 128, UseSystemPasswordChar = true };
    private readonly TextBox _repetir = new() { Width = 270, MaxLength = 128, UseSystemPasswordChar = true };
    private readonly ComboBox _rol = new() { Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };

    public string? UsuarioCreado { get; private set; }

    public FormCrearUsuario(UsuarioRepositorio usuarios, SesionUsuario administrador)
    {
        _usuarios = usuarios;
        _admin = administrador;
        Text = "AuditaActas — Crear cuenta";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ClientSize = new Size(420, 330);

        _rol.DataSource = Enum.GetValues<RolUsuario>();
        _rol.SelectedItem = RolUsuario.Operador;

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, Padding = new Padding(22), AutoScroll = true
        };
        panel.Controls.Add(new Label { Text = "Nombre de usuario (3–32 caracteres)", AutoSize = true });
        panel.Controls.Add(_nombre);
        panel.Controls.Add(new Label { Text = "Contraseña (mínimo 12 caracteres)", AutoSize = true });
        panel.Controls.Add(_clave);
        panel.Controls.Add(new Label { Text = "Repetir contraseña", AutoSize = true });
        panel.Controls.Add(_repetir);
        panel.Controls.Add(new Label { Text = "Rol de la cuenta", AutoSize = true });
        panel.Controls.Add(_rol);
        var guardar = new Button { Text = "Crear usuario", Width = 270, Height = 36, Margin = new Padding(0, 14, 0, 0) };
        guardar.Click += Crear;
        AcceptButton = guardar;
        panel.Controls.Add(guardar);
        Controls.Add(panel);
    }

    private void Crear(object? sender, EventArgs e)
    {
        if (_clave.Text != _repetir.Text)
        {
            MessageBox.Show("Las contraseñas no coinciden.", "Datos de acceso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            var rol = (RolUsuario)(_rol.SelectedItem ?? RolUsuario.Operador);
            _usuarios.CrearUsuario(_admin, _nombre.Text, _clave.Text, rol);
            UsuarioCreado = _nombre.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) when (ex is ArgumentException or UnauthorizedAccessException or Microsoft.Data.Sqlite.SqliteException)
        {
            MessageBox.Show("No se pudo crear la cuenta: " + ex.Message, "Datos de acceso",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
