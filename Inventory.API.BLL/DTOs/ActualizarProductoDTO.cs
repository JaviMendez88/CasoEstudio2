namespace Inventory.API.BLL.DTOs
{
    public record ActualizarProductoDTO
    {
        public int IdProducto { get; set; }

        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }

        public decimal Precio { get; set; }

        public bool Disponible { get; set; }
    }
}
