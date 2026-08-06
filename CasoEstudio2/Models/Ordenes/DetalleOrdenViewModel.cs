namespace CasoEstudio2.Models.Ordenes
{
    public class DetalleOrdenViewModel
    {
        public int IdOrden { get; set; }

        public DateTime FechaOrden { get; set; }

        public string Estado { get; set; } = string.Empty;

        public decimal Total { get; set; }

        // Línea de producto (el modelo actual solo admite un producto por orden)
        public int IdProducto { get; set; }

        public string NombreProducto { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal SubTotal { get; set; }

        public bool PuedeCancelarse => Estado != EstadosOrden.Cancelada;
    }
}