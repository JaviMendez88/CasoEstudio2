namespace Orders.API.BLL.DTOs
{
    public record CrearOrdenDTO
    {
        public int IdProducto { get; set; }

        public int Cantidad { get; set; }
    }
}