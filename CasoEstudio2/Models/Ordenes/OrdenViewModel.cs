namespace CasoEstudio2.Models.Ordenes
{
    public class OrdenViewModel
    {
        public int IdOrden { get; set; }

        public DateTime FechaOrden { get; set; }

        public string Estado { get; set; } = string.Empty;

        public decimal Total { get; set; }

        // Propiedad de conveniencia para la vista para mostrar botón de cancelar.
        public bool PuedeCancelarse => Estado != EstadosOrden.Cancelada;
    }
}