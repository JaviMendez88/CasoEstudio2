using Orders.API.DAL.Entidades;

namespace Orders.API.DAL.Repositorios
{
    public interface IDetalleOrdenRepositorio
    {
        Task<List<DetalleOrden>> ObtenerTodosLosDetallesAsync();

        Task<DetalleOrden?> ObtenerDetallePorIdAsync(int id);

        Task<DetalleOrden?> ObtenerDetallePorOrdenIdAsync(int idOrden);

        Task<bool> AgregarDetalleAsync(DetalleOrden detalleOrden);

        Task<bool> ActualizarDetalleAsync(DetalleOrden detalleOrden);

        Task<bool> EliminarDetalleAsync(int id);
    }
}