using SistemaInventario.Data;
using SistemaInventario.Models;

namespace SistemaInventario.Forms
{
    public partial class FrmConsultas : Form
    {
        private readonly ExistenciaRepository _existenciaRepository = new();
        private readonly TransaccionRepository _transaccionRepository = new();
        private readonly AlmacenRepository _almacenRepository = new();
        private readonly ArticuloRepository _articuloRepository = new();

        public FrmConsultas()
        {
            InitializeComponent();
            CargarFiltros();
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new Label();
            this.pnlFiltros = new Panel();
            this.lblAlmacen = new Label();
            this.cboAlmacen = new ComboBox();
            this.lblArticulo = new Label();
            this.cboArticulo = new ComboBox();
            this.lblFechaDesde = new Label();
            this.dtpFechaDesde = new DateTimePicker();
            this.lblFechaHasta = new Label();
            this.dtpFechaHasta = new DateTimePicker();
            this.lblTipoConsulta = new Label();
            this.cboTipoConsulta = new ComboBox();
            this.btnBuscar = new Button();
            this.btnLimpiar = new Button();
            this.btnExportar = new Button();
            this.dgvResultados = new DataGridView();
            this.lblResultados = new Label();
            this.pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Size = new Size(400, 35);
            this.lblTitulo.Text = "🔍 Consulta por Criterios";

            // pnlFiltros
            this.pnlFiltros.BackColor = Color.White;
            this.pnlFiltros.BorderStyle = BorderStyle.FixedSingle;
            this.pnlFiltros.Controls.Add(this.lblTipoConsulta);
            this.pnlFiltros.Controls.Add(this.cboTipoConsulta);
            this.pnlFiltros.Controls.Add(this.lblAlmacen);
            this.pnlFiltros.Controls.Add(this.cboAlmacen);
            this.pnlFiltros.Controls.Add(this.lblArticulo);
            this.pnlFiltros.Controls.Add(this.cboArticulo);
            this.pnlFiltros.Controls.Add(this.lblFechaDesde);
            this.pnlFiltros.Controls.Add(this.dtpFechaDesde);
            this.pnlFiltros.Controls.Add(this.lblFechaHasta);
            this.pnlFiltros.Controls.Add(this.dtpFechaHasta);
            this.pnlFiltros.Controls.Add(this.btnBuscar);
            this.pnlFiltros.Controls.Add(this.btnLimpiar);
            this.pnlFiltros.Controls.Add(this.btnExportar);
            this.pnlFiltros.Location = new Point(20, 55);
            this.pnlFiltros.Size = new Size(860, 100);

            // lblTipoConsulta
            this.lblTipoConsulta.Location = new Point(15, 12);
            this.lblTipoConsulta.Size = new Size(100, 18);
            this.lblTipoConsulta.Text = "Tipo Consulta:";

            // cboTipoConsulta
            this.cboTipoConsulta.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTipoConsulta.Items.AddRange(new object[] { "Existencias", "Transacciones" });
            this.cboTipoConsulta.Location = new Point(15, 32);
            this.cboTipoConsulta.Size = new Size(140, 25);
            this.cboTipoConsulta.SelectedIndex = 0;

            // lblAlmacen
            this.lblAlmacen.Location = new Point(170, 12);
            this.lblAlmacen.Size = new Size(60, 18);
            this.lblAlmacen.Text = "Almacén:";

            // cboAlmacen
            this.cboAlmacen.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboAlmacen.Location = new Point(170, 32);
            this.cboAlmacen.Size = new Size(150, 25);

            // lblArticulo
            this.lblArticulo.Location = new Point(335, 12);
            this.lblArticulo.Size = new Size(60, 18);
            this.lblArticulo.Text = "Artículo:";

            // cboArticulo
            this.cboArticulo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboArticulo.Location = new Point(335, 32);
            this.cboArticulo.Size = new Size(170, 25);

            // lblFechaDesde
            this.lblFechaDesde.Location = new Point(520, 12);
            this.lblFechaDesde.Size = new Size(80, 18);
            this.lblFechaDesde.Text = "Fecha Desde:";

            // dtpFechaDesde
            this.dtpFechaDesde.Format = DateTimePickerFormat.Short;
            this.dtpFechaDesde.Location = new Point(520, 32);
            this.dtpFechaDesde.Size = new Size(100, 25);

            // lblFechaHasta
            this.lblFechaHasta.Location = new Point(635, 12);
            this.lblFechaHasta.Size = new Size(80, 18);
            this.lblFechaHasta.Text = "Fecha Hasta:";

            // dtpFechaHasta
            this.dtpFechaHasta.Format = DateTimePickerFormat.Short;
            this.dtpFechaHasta.Location = new Point(635, 32);
            this.dtpFechaHasta.Size = new Size(100, 25);

            // btnBuscar
            this.btnBuscar.BackColor = Color.FromArgb(37, 99, 235);
            this.btnBuscar.FlatStyle = FlatStyle.Flat;
            this.btnBuscar.ForeColor = Color.White;
            this.btnBuscar.Location = new Point(760, 15);
            this.btnBuscar.Size = new Size(85, 32);
            this.btnBuscar.Text = "🔍 Buscar";
            this.btnBuscar.Click += BtnBuscar_Click;

            // btnLimpiar
            this.btnLimpiar.BackColor = Color.FromArgb(107, 114, 128);
            this.btnLimpiar.FlatStyle = FlatStyle.Flat;
            this.btnLimpiar.ForeColor = Color.White;
            this.btnLimpiar.Location = new Point(760, 55);
            this.btnLimpiar.Size = new Size(85, 32);
            this.btnLimpiar.Text = "🔄 Limpiar";
            this.btnLimpiar.Click += BtnLimpiar_Click;

            // btnExportar
            this.btnExportar.BackColor = Color.FromArgb(34, 197, 94);
            this.btnExportar.FlatStyle = FlatStyle.Flat;
            this.btnExportar.ForeColor = Color.White;
            this.btnExportar.Location = new Point(15, 62);
            this.btnExportar.Size = new Size(140, 28);
            this.btnExportar.Text = "📄 Exportar CSV";
            this.btnExportar.Click += BtnExportar_Click;

            // lblResultados
            this.lblResultados.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblResultados.Location = new Point(20, 165);
            this.lblResultados.Size = new Size(300, 20);
            this.lblResultados.Text = "Resultados:";

            // dgvResultados
            this.dgvResultados.AllowUserToAddRows = false;
            this.dgvResultados.AllowUserToDeleteRows = false;
            this.dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResultados.BackgroundColor = Color.White;
            this.dgvResultados.BorderStyle = BorderStyle.None;
            this.dgvResultados.Location = new Point(20, 190);
            this.dgvResultados.ReadOnly = true;
            this.dgvResultados.RowHeadersVisible = false;
            this.dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvResultados.Size = new Size(860, 320);

            // FrmConsultas
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(900, 530);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.lblResultados);
            this.Controls.Add(this.dgvResultados);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmConsultas";
            this.Text = "Consulta por Criterios";
            this.StartPosition = FormStartPosition.CenterParent;
            this.pnlFiltros.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            this.ResumeLayout(false);
        }

        private void CargarFiltros()
        {
            // Almacenes
            var almacenes = _almacenRepository.ObtenerActivos().ToList();
            almacenes.Insert(0, new Almacen { Id = 0, Nombre = "-- Todos --" });
            cboAlmacen.DataSource = almacenes;
            cboAlmacen.DisplayMember = "Nombre";
            cboAlmacen.ValueMember = "Id";

            // Artículos
            var articulos = _articuloRepository.ObtenerActivos().ToList();
            articulos.Insert(0, new Articulo { Id = 0, Nombre = "-- Todos --" });
            cboArticulo.DataSource = articulos;
            cboArticulo.DisplayMember = "Nombre";
            cboArticulo.ValueMember = "Id";

            // Fechas
            dtpFechaDesde.Value = DateTime.Now.AddMonths(-1);
            dtpFechaHasta.Value = DateTime.Now;
        }

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            int? almacenId = (int?)cboAlmacen.SelectedValue;
            if (almacenId == 0) almacenId = null;

            int? articuloId = (int?)cboArticulo.SelectedValue;
            if (articuloId == 0) articuloId = null;

            var fechaDesde = dtpFechaDesde.Value.Date;
            var fechaHasta = dtpFechaHasta.Value.Date.AddDays(1).AddSeconds(-1);

            if (cboTipoConsulta.SelectedIndex == 0)
            {
                // Consulta de Existencias
                var resultados = _existenciaRepository.BuscarPorCriterios(almacenId, articuloId, fechaDesde, fechaHasta).ToList();
                dgvResultados.DataSource = resultados;
                lblResultados.Text = $"Resultados: {resultados.Count} registros de existencias";
            }
            else
            {
                // Consulta de Transacciones
                var resultados = _transaccionRepository.BuscarPorCriterios(almacenId, articuloId, null, fechaDesde, fechaHasta).ToList();
                dgvResultados.DataSource = resultados;
                lblResultados.Text = $"Resultados: {resultados.Count} transacciones";
            }

            OcultarColumnasId();
        }

        private void OcultarColumnasId()
        {
            var columnasOcultar = new[] { "Id", "ArticuloId", "AlmacenId", "UsuarioId" };
            foreach (var col in columnasOcultar)
            {
                if (dgvResultados.Columns.Contains(col))
                    dgvResultados.Columns[col].Visible = false;
            }
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            cboTipoConsulta.SelectedIndex = 0;
            cboAlmacen.SelectedIndex = 0;
            cboArticulo.SelectedIndex = 0;
            dtpFechaDesde.Value = DateTime.Now.AddMonths(-1);
            dtpFechaHasta.Value = DateTime.Now;
            dgvResultados.DataSource = null;
            lblResultados.Text = "Resultados:";
        }

        private void BtnExportar_Click(object? sender, EventArgs e)
        {
            if (dgvResultados.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var saveDialog = new SaveFileDialog();
            saveDialog.Filter = "CSV files (*.csv)|*.csv";
            saveDialog.FileName = $"Consulta_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var writer = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8);
                    
                    // Encabezados
                    var headers = new List<string>();
                    foreach (DataGridViewColumn col in dgvResultados.Columns)
                    {
                        if (col.Visible)
                            headers.Add(col.HeaderText);
                    }
                    writer.WriteLine(string.Join(",", headers));

                    // Datos
                    foreach (DataGridViewRow row in dgvResultados.Rows)
                    {
                        var values = new List<string>();
                        foreach (DataGridViewColumn col in dgvResultados.Columns)
                        {
                            if (col.Visible)
                            {
                                var value = row.Cells[col.Index].Value?.ToString() ?? "";
                                values.Add($"\"{value}\"");
                            }
                        }
                        writer.WriteLine(string.Join(",", values));
                    }

                    MessageBox.Show("Archivo exportado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private Label lblTitulo;
        private Panel pnlFiltros;
        private Label lblTipoConsulta;
        private ComboBox cboTipoConsulta;
        private Label lblAlmacen;
        private ComboBox cboAlmacen;
        private Label lblArticulo;
        private ComboBox cboArticulo;
        private Label lblFechaDesde;
        private DateTimePicker dtpFechaDesde;
        private Label lblFechaHasta;
        private DateTimePicker dtpFechaHasta;
        private Button btnBuscar;
        private Button btnLimpiar;
        private Button btnExportar;
        private Label lblResultados;
        private DataGridView dgvResultados;
    }
}
