using Orders.API.BLL.DTOs;

namespace Orders.API.BLL.ServicioIntegracion
{
    public interface IInventarioApiServicio
    {
        Task<ProductoInventarioDto?> ObtenerProductoAsync(int idProducto);

        Task<bool> VerificarStockAsync(int idProducto);

        Task<bool> ActualizarStockAsync(int idProducto, int cantidad);
    }
}