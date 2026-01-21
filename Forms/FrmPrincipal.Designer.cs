namespace SistemaInventario.Forms
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip = new MenuStrip();
            this.menuArchivo = new ToolStripMenuItem();
            this.menuCerrarSesion = new ToolStripMenuItem();
            this.menuSalir = new ToolStripMenuItem();
            this.menuCatalogos = new ToolStripMenuItem();
            this.menuTiposInventario = new ToolStripMenuItem();
            this.menuArticulos = new ToolStripMenuItem();
            this.menuAlmacenes = new ToolStripMenuItem();
            this.menuInventario = new ToolStripMenuItem();
            this.menuExistencias = new ToolStripMenuItem();
            this.menuTransacciones = new ToolStripMenuItem();
            this.menuConsultas = new ToolStripMenuItem();
            this.menuConsultaCriterios = new ToolStripMenuItem();
            this.menuReporteReorden = new ToolStripMenuItem();
            this.menuAdministracion = new ToolStripMenuItem();
            this.menuUsuarios = new ToolStripMenuItem();
            this.statusStrip = new StatusStrip();
            this.lblUsuarioActual = new ToolStripStatusLabel();
            this.lblRol = new ToolStripStatusLabel();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // menuStrip
            this.menuStrip.BackColor = Color.FromArgb(37, 99, 235);
            this.menuStrip.Font = new Font("Segoe UI", 10F);
            this.menuStrip.Items.AddRange(new ToolStripItem[] {
                this.menuArchivo,
                this.menuCatalogos,
                this.menuInventario,
                this.menuConsultas,
                this.menuAdministracion
            });
            this.menuStrip.Location = new Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new Padding(8, 4, 0, 4);
            this.menuStrip.Size = new Size(1024, 35);

            // menuArchivo
            this.menuArchivo.ForeColor = Color.White;
            this.menuArchivo.Name = "menuArchivo";
            this.menuArchivo.Text = "📁 Archivo";
            this.menuArchivo.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuCerrarSesion,
                new ToolStripSeparator(),
                this.menuSalir
            });

            // menuCerrarSesion
            this.menuCerrarSesion.Name = "menuCerrarSesion";
            this.menuCerrarSesion.Text = "Cerrar Sesión";
            this.menuCerrarSesion.Click += new EventHandler(this.menuCerrarSesion_Click);

            // menuSalir
            this.menuSalir.Name = "menuSalir";
            this.menuSalir.Text = "Salir";
            this.menuSalir.Click += new EventHandler(this.menuSalir_Click);

            // menuCatalogos
            this.menuCatalogos.ForeColor = Color.White;
            this.menuCatalogos.Name = "menuCatalogos";
            this.menuCatalogos.Text = "📋 Catálogos";
            this.menuCatalogos.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuTiposInventario,
                this.menuArticulos,
                this.menuAlmacenes
            });

            // menuTiposInventario
            this.menuTiposInventario.Name = "menuTiposInventario";
            this.menuTiposInventario.Text = "Tipos de Inventario";
            this.menuTiposInventario.Click += new EventHandler(this.menuTiposInventario_Click);

            // menuArticulos
            this.menuArticulos.Name = "menuArticulos";
            this.menuArticulos.Text = "Artículos";
            this.menuArticulos.Click += new EventHandler(this.menuArticulos_Click);

            // menuAlmacenes
            this.menuAlmacenes.Name = "menuAlmacenes";
            this.menuAlmacenes.Text = "Almacenes";
            this.menuAlmacenes.Click += new EventHandler(this.menuAlmacenes_Click);

            // menuInventario
            this.menuInventario.ForeColor = Color.White;
            this.menuInventario.Name = "menuInventario";
            this.menuInventario.Text = "📦 Inventario";
            this.menuInventario.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuExistencias,
                this.menuTransacciones
            });

            // menuExistencias
            this.menuExistencias.Name = "menuExistencias";
            this.menuExistencias.Text = "Existencias por Almacén";
            this.menuExistencias.Click += new EventHandler(this.menuExistencias_Click);

            // menuTransacciones
            this.menuTransacciones.Name = "menuTransacciones";
            this.menuTransacciones.Text = "Transacciones";
            this.menuTransacciones.Click += new EventHandler(this.menuTransacciones_Click);

            // menuConsultas
            this.menuConsultas.ForeColor = Color.White;
            this.menuConsultas.Name = "menuConsultas";
            this.menuConsultas.Text = "🔍 Consultas";
            this.menuConsultas.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuConsultaCriterios,
                this.menuReporteReorden
            });

            // menuConsultaCriterios
            this.menuConsultaCriterios.Name = "menuConsultaCriterios";
            this.menuConsultaCriterios.Text = "Consulta por Criterios";
            this.menuConsultaCriterios.Click += new EventHandler(this.menuConsultaCriterios_Click);

            // menuReporteReorden
            this.menuReporteReorden.Name = "menuReporteReorden";
            this.menuReporteReorden.Text = "Artículos Bajo Punto de Reorden";
            this.menuReporteReorden.Click += new EventHandler(this.menuReporteReorden_Click);

            // menuAdministracion
            this.menuAdministracion.ForeColor = Color.White;
            this.menuAdministracion.Name = "menuAdministracion";
            this.menuAdministracion.Text = "⚙️ Administración";
            this.menuAdministracion.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuUsuarios
            });

            // menuUsuarios
            this.menuUsuarios.Name = "menuUsuarios";
            this.menuUsuarios.Text = "Usuarios";
            this.menuUsuarios.Click += new EventHandler(this.menuUsuarios_Click);

            // statusStrip
            this.statusStrip.BackColor = Color.FromArgb(30, 58, 138);
            this.statusStrip.Items.AddRange(new ToolStripItem[] {
                this.lblUsuarioActual,
                this.lblRol
            });
            this.statusStrip.Location = new Point(0, 721);
            this.statusStrip.Name = "statusStrip";

            // lblUsuarioActual
            this.lblUsuarioActual.ForeColor = Color.White;
            this.lblUsuarioActual.Name = "lblUsuarioActual";
            this.lblUsuarioActual.Text = "Usuario: ";

            // lblRol
            this.lblRol.ForeColor = Color.LightGray;
            this.lblRol.Name = "lblRol";
            this.lblRol.Text = "| Rol: ";

            // FrmPrincipal
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(1200, 750);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "FrmPrincipal";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sistema de Inventario";
            this.WindowState = FormWindowState.Maximized;
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private MenuStrip menuStrip;
        private ToolStripMenuItem menuArchivo;
        private ToolStripMenuItem menuCerrarSesion;
        private ToolStripMenuItem menuSalir;
        private ToolStripMenuItem menuCatalogos;
        private ToolStripMenuItem menuTiposInventario;
        private ToolStripMenuItem menuArticulos;
        private ToolStripMenuItem menuAlmacenes;
        private ToolStripMenuItem menuInventario;
        private ToolStripMenuItem menuExistencias;
        private ToolStripMenuItem menuTransacciones;
        private ToolStripMenuItem menuConsultas;
        private ToolStripMenuItem menuConsultaCriterios;
        private ToolStripMenuItem menuReporteReorden;
        private ToolStripMenuItem menuAdministracion;
        private ToolStripMenuItem menuUsuarios;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblUsuarioActual;
        private ToolStripStatusLabel lblRol;
    }
}
