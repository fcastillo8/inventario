namespace SistemaInventario.Forms
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
            ConfigurarAcceso();
            MostrarInfoUsuario();
        }

        private void ConfigurarAcceso()
        {
            var usuario = FrmLogin.UsuarioActual;
            if (usuario?.Rol != "Administrador")
            {
                // Los operadores no tienen acceso a administración
                menuAdministracion.Visible = false;
            }
        }

        private void MostrarInfoUsuario()
        {
            var usuario = FrmLogin.UsuarioActual;
            if (usuario != null)
            {
                lblUsuarioActual.Text = $"Usuario: {usuario.NombreUsuario}";
                lblRol.Text = $"| Rol: {usuario.Rol}";
            }
        }

        private void AbrirFormulario<T>() where T : Form, new()
        {
            // Verificar si ya está abierto
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is T)
                {
                    frm.Activate();
                    return;
                }
            }

            // Crear nuevo formulario
            var form = new T();
            form.MdiParent = this;
            form.Show();
        }

        // Menú Archivo
        private void menuCerrarSesion_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea cerrar sesión?", "Confirmar", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void menuSalir_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir del sistema?", "Confirmar", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Menú Catálogos
        private void menuTiposInventario_Click(object? sender, EventArgs e)
        {
            AbrirFormulario<FrmTiposInventario>();
        }

        private void menuArticulos_Click(object? sender, EventArgs e)
        {
            AbrirFormulario<FrmArticulos>();
        }

        private void menuAlmacenes_Click(object? sender, EventArgs e)
        {
            AbrirFormulario<FrmAlmacenes>();
        }

        // Menú Inventario
        private void menuExistencias_Click(object? sender, EventArgs e)
        {
            AbrirFormulario<FrmExistencias>();
        }

        private void menuTransacciones_Click(object? sender, EventArgs e)
        {
            AbrirFormulario<FrmTransacciones>();
        }

        // Menú Consultas
        private void menuConsultaCriterios_Click(object? sender, EventArgs e)
        {
            AbrirFormulario<FrmConsultas>();
        }

        private void menuReporteReorden_Click(object? sender, EventArgs e)
        {
            AbrirFormulario<FrmReporteReorden>();
        }

        // Menú Administración
        private void menuUsuarios_Click(object? sender, EventArgs e)
        {
            AbrirFormulario<FrmUsuarios>();
        }
    }
}
