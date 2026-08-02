using Orders.API.DAL.Entidades;

namespace Orders.API.DAL.Repositorios
{
    public interface IOrdenRepositorio
    {
        Task<List<Orden>> ObtenerTodasLasOrdenesAsync();

        Task<Orden?> ObtenerOrdenPorIdAsync(int id);

        Task<Orden> AgregarOrdenAsync(Orden orden);

        Task<bool> ActualizarOrdenAsync(Orden orden);

        Task<bool> EliminarOrdenAsync(int id);
    }
}