using SistemaInventario.Data;
using SistemaInventario.Models;

namespace SistemaInventario.Forms
{
    public partial class FrmExistencias : Form
    {
        private readonly ExistenciaRepository _repository = new();
        private readonly AlmacenRepository _almacenRepository = new();
        private readonly ArticuloRepository _articuloRepository = new();

        public FrmExistencias()
        {
            InitializeComponent();
            CargarFiltros();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            this.pnlFiltros = new Panel();
            this.lblAlmacen = new Label();
            this.cboAlmacen = new ComboBox();
            this.btnFiltrar = new Button();
            this.btnLimpiar = new Button();
            this.dgvDatos = new DataGridView();
            this.lblTitulo = new Label();
            this.pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Size = new Size(400, 35);
            this.lblTitulo.Text = "📊 Existencias por Almacén";

            // pnlFiltros
            this.pnlFiltros.BackColor = Color.White;
            this.pnlFiltros.BorderStyle = BorderStyle.FixedSingle;
            this.pnlFiltros.Controls.Add(this.lblAlmacen);
            this.pnlFiltros.Controls.Add(this.cboAlmacen);
            this.pnlFiltros.Controls.Add(this.btnFiltrar);
            this.pnlFiltros.Controls.Add(this.btnLimpiar);
            this.pnlFiltros.Location = new Point(20, 55);
            this.pnlFiltros.Size = new Size(760, 60);

            // lblAlmacen
            this.lblAlmacen.Location = new Point(15, 20);
            this.lblAlmacen.Size = new Size(60, 20);
            this.lblAlmacen.Text = "Almacén:";

            // cboAlmacen
            this.cboAlmacen.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboAlmacen.Location = new Point(80, 17);
            this.cboAlmacen.Size = new Size(250, 25);

            // btnFiltrar
            this.btnFiltrar.BackColor = Color.FromArgb(37, 99, 235);
            this.btnFiltrar.FlatStyle = FlatStyle.Flat;
            this.btnFiltrar.ForeColor = Color.White;
            this.btnFiltrar.Location = new Point(550, 14);
            this.btnFiltrar.Size = new Size(90, 32);
            this.btnFiltrar.Text = "🔍 Filtrar";
            this.btnFiltrar.Click += BtnFiltrar_Click;

            // btnLimpiar
            this.btnLimpiar.BackColor = Color.FromArgb(107, 114, 128);
            this.btnLimpiar.FlatStyle = FlatStyle.Flat;
            this.btnLimpiar.ForeColor = Color.White;
            this.btnLimpiar.Location = new Point(650, 14);
            this.btnLimpiar.Size = new Size(90, 32);
            this.btnLimpiar.Text = "🔄 Limpiar";
            this.btnLimpiar.Click += BtnLimpiar_Click;

            // dgvDatos
            this.dgvDatos.AllowUserToAddRows = false;
            this.dgvDatos.AllowUserToDeleteRows = false;
            this.dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDatos.BackgroundColor = Color.White;
            this.dgvDatos.BorderStyle = BorderStyle.None;
            this.dgvDatos.Location = new Point(20, 130);
            this.dgvDatos.ReadOnly = true;
            this.dgvDatos.RowHeadersVisible = false;
            this.dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatos.Size = new Size(760, 350);

            // FrmExistencias
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(800, 500);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.dgvDatos);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmExistencias";
            this.Text = "Existencias por Almacén";
            this.StartPosition = FormStartPosition.CenterParent;
            this.pnlFiltros.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.ResumeLayout(false);
        }

        private void CargarFiltros()
        {
            var almacenes = _almacenRepository.ObtenerActivos().ToList();
            almacenes.Insert(0, new Almacen { Id = 0, Nombre = "-- Todos --" });
            cboAlmacen.DataSource = almacenes;
            cboAlmacen.DisplayMember = "Nombre";
            cboAlmacen.ValueMember = "Id";
        }

        private void CargarDatos()
        {
            var existencias = _repository.ObtenerTodas().ToList();
            dgvDatos.DataSource = existencias;
            FormatearGrid();
        }

        private void FormatearGrid()
        {
            if (dgvDatos.Columns.Contains("Id")) dgvDatos.Columns["Id"].Visible = false;
            if (dgvDatos.Columns.Contains("ArticuloId")) dgvDatos.Columns["ArticuloId"].Visible = false;
            if (dgvDatos.Columns.Contains("AlmacenId")) dgvDatos.Columns["AlmacenId"].Visible = false;

            // Resaltar filas bajo punto de reorden
            foreach (DataGridViewRow row in dgvDatos.Rows)
            {
                var existencia = row.DataBoundItem as Existencia;
                if (existencia != null && existencia.CantidadDisponible < existencia.PuntoReorden)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                }
            }
        }

        private void BtnFiltrar_Click(object? sender, EventArgs e)
        {
            int? almacenId = (int?)cboAlmacen.SelectedValue;
            if (almacenId == 0) almacenId = null;

            var existencias = _repository.BuscarPorCriterios(almacenId, null, null, null).ToList();
            dgvDatos.DataSource = existencias;
            FormatearGrid();
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            cboAlmacen.SelectedIndex = 0;
            CargarDatos();
        }

        private Panel pnlFiltros;
        private Label lblTitulo;
        private Label lblAlmacen;
        private ComboBox cboAlmacen;
        private Button btnFiltrar;
        private Button btnLimpiar;
        private DataGridView dgvDatos;
    }
}
