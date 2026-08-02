namespace Inventory.API.BLL.DTOs
{
    public record ActualizarStockDTO
    {
        public int IdProducto { get; set; }

        public int Cantidad { get; set; }
    }
}