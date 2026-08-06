namespace CasoEstudio2.Models.Productos
{
    public class ProductoViewModel
    {
        public int IdProducto { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public bool Disponible { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}