using Orders.API.BLL.DTOs;

namespace Orders.API.BLL.Servicios
{
    public interface IDetalleOrdenServicio
    {
        Task<List<DetalleOrdenDTO>> ObtenerTodosLosDetallesAsync();

        Task<DetalleOrdenDTO?> ObtenerDetallePorIdAsync(int id);

        Task<DetalleOrdenDTO?> ObtenerDetallePorOrdenIdAsync(int idOrden);

        Task<bool> AgregarDetalleAsync(DetalleOrdenDTO detalle);

        Task<bool> ActualizarDetalleAsync(DetalleOrdenDTO detalle);

        Task<bool> EliminarDetalleAsync(int id);
    }
}