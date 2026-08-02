using Inventory.API.DAL.Entidades;

namespace Inventory.API.DAL.Repositorios
{
    public interface IProductoRepositorio
    {
        Task<List<Producto>> ObtenerTodosLosProductosAsync();

        Task<Producto?> ObtenerProductoPorIdAsync(int id);

        Task<bool> AgregarProductoAsync(Producto producto);

        Task<bool> ActualizarProductoAsync(Producto producto);

        Task<bool> EliminarProductoAsync(int id);
    }
}