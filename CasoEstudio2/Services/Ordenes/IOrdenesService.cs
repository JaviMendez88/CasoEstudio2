using CasoEstudio2.Models.Ordenes;

namespace CasoEstudio2.Services.Ordenes
{
    public interface IOrdenesService
    {
        Task<List<OrdenViewModel>> ObtenerOrdenesAsync();

        Task<DetalleOrdenViewModel?> ObtenerOrdenPorIdAsync(int id);

        Task<bool> CrearOrdenAsync(CrearOrdenViewModel orden);

        Task<bool> CancelarOrdenAsync(int id);

        Task<bool> EliminarOrdenAsync(int id);
    }
}