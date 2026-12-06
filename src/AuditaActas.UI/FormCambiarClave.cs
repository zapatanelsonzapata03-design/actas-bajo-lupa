using AuditaActas.Aplicacion;
using AuditaActas.Infraestructura;

namespace AuditaActas.UI;

public sealed class FormCambiarClave : Form
{
    private readonly UsuarioRepositorio _usuarios;
    private readonly SesionUsuario _sesion;
    private readonly TextBox _actual = new() { UseSystemPasswordChar = true, Width = 270, MaxLength = 128 };
    private readonly TextBox _nueva = new() { UseSystemPasswordChar = true, Width = 270, MaxLength = 128 };
    private readonly TextBox _confirmar = new() { UseSystemPasswordChar = true, Width = 270, MaxLength = 128 };

    public FormCambiarClave(UsuarioRepositorio usuarios, SesionUsuario sesion)
    {
        _usuarios = usuarios;
        _sesion = sesion;
        Text = "AuditaActas — Cambiar contraseña";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ClientSize = new Size(415, 305);

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true, Padding = new Padding(22)
        };
        panel.Controls.Add(new Label { AutoSize = true, Text = $"Cuenta: {_sesion.NombreUsuario}" });
        panel.Controls.Add(new Label { AutoSize = true, Text = "Contraseña actual" });
        panel.Controls.Add(_actual);
        panel.Controls.Add(new Label { AutoSize = true, Text = "Nueva contraseña (12–128 caracteres)" });
        panel.Controls.Add(_nueva);
        panel.Controls.Add(new Label { AutoSize = true, Text = "Repetir nueva contraseña" });
        panel.Controls.Add(_confirmar);
        var guardar = new Button
        {
            Width = 270, Height = 34, Text = "Actualizar contraseña", Margin = new Padding(0, 12, 0, 0)
        };
        guardar.Click += Guardar;
        AcceptButton = guardar;
        panel.Controls.Add(guardar);
        Controls.Add(panel);
    }

    private void Guardar(object? sender, EventArgs e)
    {
        if (_nueva.Text != _confirmar.Text)
        {
            MessageBox.Show("La confirmación no coincide con la contraseña nueva.",
                "Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_actual.Text == _nueva.Text)
        {
            MessageBox.Show("La nueva contraseña debe ser diferente de la actual.",
                "Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            if (!_usuarios.CambiarClave(_sesion, _actual.Text, _nueva.Text))
            {
                MessageBox.Show("La contraseña actual es incorrecta o la cuenta está bloqueada.",
                    "Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Contraseña actualizada. En el próximo inicio use su nueva contraseña.",
                "AuditaActas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
