namespace Inventory.API.BLL.DTOs
{
    public record CrearProductoDTO
    {
        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }

        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public bool Disponible { get; set; }
    }
}