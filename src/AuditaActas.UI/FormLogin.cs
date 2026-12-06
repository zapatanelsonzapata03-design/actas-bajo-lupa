using AuditaActas.Aplicacion;
using AuditaActas.Infraestructura;

namespace AuditaActas.UI;

/// <summary>Acceso obligatorio: primera ejecución crea un administrador; después verifica contraseña.</summary>
public sealed class FormLogin : Form
{
    private readonly UsuarioRepositorio _repositorio;
    private readonly TextBox _usuario = new() { Width = 260, MaxLength = 32 };
    private readonly TextBox _clave = new() { Width = 260, UseSystemPasswordChar = true, MaxLength = 128 };
    private readonly TextBox _confirmacion = new() { Width = 260, UseSystemPasswordChar = true, MaxLength = 128 };
    private readonly bool _primerUso;

    public SesionUsuario? Sesion { get; private set; }

    public FormLogin(UsuarioRepositorio repositorio)
    {
        _repositorio = repositorio;
        _primerUso = !_repositorio.TieneUsuarios();
        Text = _primerUso ? "AuditaActas — Configurar administrador inicial" : "AuditaActas — Iniciar sesión";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(440, _primerUso ? 320 : 275);

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1,
            RowCount = _primerUso ? 8 : 6
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var encabezado = new Label
        {
            Text = _primerUso ? "Crear primera cuenta de administrador" : "Acceso seguro a AuditaActas",
            AutoSize = true, Font = new Font(Font, FontStyle.Bold), Margin = new Padding(2, 0, 0, 10)
        };
        panel.Controls.Add(encabezado);
        panel.Controls.Add(new Label { Text = "Usuario:", AutoSize = true });
        panel.Controls.Add(_usuario);
        panel.Controls.Add(new Label { Text = "Contraseña:", AutoSize = true });
        panel.Controls.Add(_clave);

        if (_primerUso)
        {
            panel.Controls.Add(new Label { Text = "Confirmar contraseña:", AutoSize = true });
            panel.Controls.Add(_confirmacion);
        }

        var btn = new Button
        {
            Text = _primerUso ? "Crear administrador e ingresar" : "Iniciar sesión",
            Width = 280, Height = 38, Margin = new Padding(0, 12, 0, 0)
        };
        btn.Click += Procesar;
        panel.Controls.Add(btn);
        AcceptButton = btn;

        var nota = new Label
        {
            Text = _primerUso ? "Use una contraseña única de 12 a 128 caracteres. No existe una clave predeterminada."
                             : "Si hay cinco intentos fallidos, la cuenta se bloquea temporalmente.",
            AutoSize = true, MaximumSize = new Size(370, 0), ForeColor = Color.DimGray,
            Margin = new Padding(0, 12, 0, 0)
        };
        panel.Controls.Add(nota);
        Controls.Add(panel);
    }

    private void Procesar(object? sender, EventArgs e)
    {
        try
        {
            if (_primerUso)
            {
                if (_clave.Text != _confirmacion.Text)
                {
                    MessageBox.Show("Las contraseñas no coinciden.", "Verificación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!_repositorio.CrearAdministradorInicial(_usuario.Text, _clave.Text))
                {
                    MessageBox.Show("La cuenta inicial ya fue creada. Reinicie para iniciar sesión.");
                    return;
                }
            }

            Sesion = _repositorio.Autenticar(_usuario.Text, _clave.Text);
            if (Sesion is null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos, o cuenta temporalmente bloqueada.",
                    "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _clave.Clear();
                _confirmacion.Clear();
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Datos inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Microsoft.Data.Sqlite.SqliteException ex)
        {
            MessageBox.Show("No se pudo guardar la cuenta. Revise el nombre de usuario. " + ex.Message,
                "Error de usuarios", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
