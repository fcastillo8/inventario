namespace SistemaInventario.Models
{
    public class Existencia
    {
        public int Id { get; set; }
        public int ArticuloId { get; set; }
        public string ArticuloCodigo { get; set; } = string.Empty; // Para joins
        public string ArticuloNombre { get; set; } = string.Empty; // Para joins
        public int AlmacenId { get; set; }
        public string AlmacenNombre { get; set; } = string.Empty; // Para joins
        public int CantidadDisponible { get; set; }
        public int PuntoReorden { get; set; } // Del artículo
        public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    }
}
