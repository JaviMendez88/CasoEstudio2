namespace Orders.API.BLL.DTOs
{
    public record OrdenDTO
    {
        public int IdOrden { get; set; }

        public DateTime FechaOrden { get; set; }

        public string Estado { get; set; } = null!;

        public decimal Total { get; set; }
    }
}