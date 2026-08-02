namespace Inventory.API.DAL.Entidades;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public int Stock { get; set; }

    public bool Disponible { get; set; }

    public DateTime FechaCreacion { get; set; }
}