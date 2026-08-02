namespace Orders.API.BLL.DTOs
{
    public record DetalleOrdenDTO
    {
        public int IdDetalle { get; set; }

        public int IdOrden { get; set; }

        public int IdProducto { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal SubTotal { get; set; }
    }
}