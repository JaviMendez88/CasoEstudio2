using Orders.API.BLL.DTOs;

namespace Orders.API.BLL.Servicios
{
    public interface IOrdenServicio
    {
        Task<List<OrdenDTO>> ObtenerTodasLasOrdenesAsync();

        Task<OrdenDTO?> ObtenerOrdenPorIdAsync(int id);

        Task<bool> AgregarOrdenAsync(CrearOrdenDTO orden);

        Task<bool> CancelarOrdenAsync(int id);

        Task<bool> EliminarOrdenAsync(int id);
    }
}