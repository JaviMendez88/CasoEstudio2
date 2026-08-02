namespace Orders.API.DAL.Entidades;

public partial class Orden
{
    public int IdOrden { get; set; }

    public DateTime FechaOrden { get; set; }

    public string Estado { get; set; } = null!;

    public decimal Total { get; set; }
}