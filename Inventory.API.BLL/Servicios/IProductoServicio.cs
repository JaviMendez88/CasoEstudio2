using Inventory.API.BLL.DTOs;

namespace Inventory.API.BLL.Servicios
{
    public interface IProductoServicio
    {
        Task<List<ProductoDTO>> ObtenerTodosLosProductosAsync();

        Task<ProductoDTO?> ObtenerProductoPorIdAsync(int id);

        Task<bool> AgregarProductoAsync(CrearProductoDTO producto);

        Task<bool> ActualizarProductoAsync(ActualizarProductoDTO producto);

        Task<bool> EliminarProductoAsync(int id);

        Task<bool> ActualizarStockAsync(ActualizarStockDTO stockDto);

        Task<bool> VerificarStockAsync(int idProducto);
    }
}