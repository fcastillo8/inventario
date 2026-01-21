using SistemaInventario.Data;
using SistemaInventario.Models;

namespace SistemaInventario.Forms
{
    public partial class FrmReporteReorden : Form
    {
        private readonly ExistenciaRepository _repository = new();

        public FrmReporteReorden()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new Label();
            this.lblDescripcion = new Label();
            this.pnlResumen = new Panel();
            this.lblTotalArticulos = new Label();
            this.dgvDatos = new DataGridView();
            this.btnActualizar = new Button();
            this.btnExportar = new Button();
            this.pnlResumen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(185, 28, 28);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Size = new Size(600, 40);
            this.lblTitulo.Text = "⚠️ Artículos Bajo Punto de Reorden";

            // lblDescripcion
            this.lblDescripcion.Font = new Font("Segoe UI", 10F);
            this.lblDescripcion.ForeColor = Color.Gray;
            this.lblDescripcion.Location = new Point(22, 55);
            this.lblDescripcion.Size = new Size(600, 20);
            this.lblDescripcion.Text = "Listado de artículos cuya existencia está por debajo del punto de reorden establecido.";

            // pnlResumen
            this.pnlResumen.BackColor = Color.FromArgb(254, 226, 226);
            this.pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.lblTotalArticulos);
            this.pnlResumen.Location = new Point(20, 85);
            this.pnlResumen.Size = new Size(300, 50);

            // lblTotalArticulos
            this.lblTotalArticulos.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTotalArticulos.ForeColor = Color.FromArgb(185, 28, 28);
            this.lblTotalArticulos.Location = new Point(15, 10);
            this.lblTotalArticulos.Size = new Size(270, 28);
            this.lblTotalArticulos.Text = "Total: 0 artículos";

            // btnActualizar
            this.btnActualizar.BackColor = Color.FromArgb(37, 99, 235);
            this.btnActualizar.FlatStyle = FlatStyle.Flat;
            this.btnActualizar.ForeColor = Color.White;
            this.btnActualizar.Location = new Point(610, 93);
            this.btnActualizar.Size = new Size(120, 35);
            this.btnActualizar.Text = "🔄 Actualizar";
            this.btnActualizar.Click += BtnActualizar_Click;

            // btnExportar
            this.btnExportar.BackColor = Color.FromArgb(34, 197, 94);
            this.btnExportar.FlatStyle = FlatStyle.Flat;
            this.btnExportar.ForeColor = Color.White;
            this.btnExportar.Location = new Point(740, 93);
            this.btnExportar.Size = new Size(120, 35);
            this.btnExportar.Text = "📄 Exportar";
            this.btnExportar.Click += BtnExportar_Click;

            // dgvDatos
            this.dgvDatos.AllowUserToAddRows = false;
            this.dgvDatos.AllowUserToDeleteRows = false;
            this.dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDatos.BackgroundColor = Color.White;
            this.dgvDatos.BorderStyle = BorderStyle.None;
            this.dgvDatos.Location = new Point(20, 150);
            this.dgvDatos.ReadOnly = true;
            this.dgvDatos.RowHeadersVisible = false;
            this.dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatos.Size = new Size(840, 350);

            // FrmReporteReorden
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(880, 520);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.dgvDatos);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmReporteReorden";
            this.Text = "Reporte - Artículos Bajo Punto de Reorden";
            this.StartPosition = FormStartPosition.CenterParent;
            this.pnlResumen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.ResumeLayout(false);
        }

        private void CargarDatos()
        {
            var articulos = _repository.ObtenerBajoPuntoReorden().ToList();
            dgvDatos.DataSource = articulos;

            lblTotalArticulos.Text = $"Total: {articulos.Count} artículo(s)";

            // Ocultar columnas ID
            if (dgvDatos.Columns.Contains("Id")) dgvDatos.Columns["Id"].Visible = false;
            if (dgvDatos.Columns.Contains("ArticuloId")) dgvDatos.Columns["ArticuloId"].Visible = false;
            if (dgvDatos.Columns.Contains("AlmacenId")) dgvDatos.Columns["AlmacenId"].Visible = false;

            // Renombrar columnas para mejor legibilidad
            if (dgvDatos.Columns.Contains("ArticuloCodigo"))
                dgvDatos.Columns["ArticuloCodigo"].HeaderText = "Código";
            if (dgvDatos.Columns.Contains("ArticuloNombre"))
                dgvDatos.Columns["ArticuloNombre"].HeaderText = "Artículo";
            if (dgvDatos.Columns.Contains("AlmacenNombre"))
                dgvDatos.Columns["AlmacenNombre"].HeaderText = "Almacén";
            if (dgvDatos.Columns.Contains("CantidadDisponible"))
                dgvDatos.Columns["CantidadDisponible"].HeaderText = "Stock Actual";
            if (dgvDatos.Columns.Contains("PuntoReorden"))
                dgvDatos.Columns["PuntoReorden"].HeaderText = "Punto Reorden";

            // Colorear todas las filas de rojo
            foreach (DataGridViewRow row in dgvDatos.Rows)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
            }
        }

        private void BtnActualizar_Click(object? sender, EventArgs e)
        {
            CargarDatos();
            MessageBox.Show("Reporte actualizado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnExportar_Click(object? sender, EventArgs e)
        {
            if (dgvDatos.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var saveDialog = new SaveFileDialog();
            saveDialog.Filter = "CSV files (*.csv)|*.csv";
            saveDialog.FileName = $"Reporte_Reorden_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var writer = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8);
                    
                    // Título del reporte
                    writer.WriteLine("REPORTE DE ARTÍCULOS BAJO PUNTO DE REORDEN");
                    writer.WriteLine($"Fecha de generación: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                    writer.WriteLine();

                    // Encabezados
                    var headers = new List<string>();
                    foreach (DataGridViewColumn col in dgvDatos.Columns)
                    {
                        if (col.Visible)
                            headers.Add(col.HeaderText);
                    }
                    writer.WriteLine(string.Join(",", headers));

                    // Datos
                    foreach (DataGridViewRow row in dgvDatos.Rows)
                    {
                        var values = new List<string>();
                        foreach (DataGridViewColumn col in dgvDatos.Columns)
                        {
                            if (col.Visible)
                            {
                                var value = row.Cells[col.Index].Value?.ToString() ?? "";
                                values.Add($"\"{value}\"");
                            }
                        }
                        writer.WriteLine(string.Join(",", values));
                    }

                    MessageBox.Show("Reporte exportado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private Label lblTitulo;
        private Label lblDescripcion;
        private Panel pnlResumen;
        private Label lblTotalArticulos;
        private Button btnActualizar;
        private Button btnExportar;
        private DataGridView dgvDatos;
    }
}
