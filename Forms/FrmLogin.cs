using SistemaInventario.Data;
using SistemaInventario.Models;

namespace SistemaInventario.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioRepository _usuarioRepository = new();
        public static Usuario? UsuarioActual { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
            CenterLoginPanel();
            this.Resize += (s, e) => CenterLoginPanel();
        }

        private void CenterLoginPanel()
        {
            pnlLogin.Location = new Point(
                (pnlMain.Width - pnlLogin.Width) / 2,
                (pnlMain.Height - pnlLogin.Height) / 2
            );
        }

        private void btnIngresar_Click(object? sender, EventArgs e)
        {
            lblError.Visible = false;

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MostrarError("Ingrese su nombre de usuario");
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MostrarError("Ingrese su contraseña");
                txtContrasena.Focus();
                return;
            }

            try
            {
                var usuario = _usuarioRepository.ValidarCredenciales(txtUsuario.Text.Trim(), txtContrasena.Text);

                if (usuario != null)
                {
                    UsuarioActual = usuario;
                    this.Hide();
                    
                    var frmPrincipal = new FrmPrincipal();
                    frmPrincipal.FormClosed += (s, args) => this.Close();
                    frmPrincipal.Show();
                }
                else
                {
                    MostrarError("Usuario o contraseña incorrectos");
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error de conexión: {ex.Message}");
            }
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }
    }
}
