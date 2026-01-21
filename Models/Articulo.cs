namespace SistemaInventario.Models
{
    public class Articulo
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int TipoInventarioId { get; set; }
        public string TipoInventarioNombre { get; set; } = string.Empty; // Para joins
        public decimal PrecioUnitario { get; set; }
        public int PuntoReorden { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
