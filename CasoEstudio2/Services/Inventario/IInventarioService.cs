using CasoEstudio2.Models.Productos;

namespace CasoEstudio2.Services.Inventario
{
    public interface IInventarioService
    {
        Task<List<ProductoViewModel>> ObtenerProductosAsync();

        Task<ProductoViewModel?> ObtenerProductoPorIdAsync(int id);

        Task<bool> CrearProductoAsync(CrearProductoViewModel producto);

        Task<bool> ActualizarProductoAsync(EditarProductoViewModel producto);

        Task<bool> EliminarProductoAsync(int id);

        Task<bool> ActualizarStockAsync(int idProducto, int cantidad);

        Task<bool> VerificarStockAsync(int idProducto);
    }
}