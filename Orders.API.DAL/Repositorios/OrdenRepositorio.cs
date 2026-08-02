using Orders.API.DAL.Data;
using Orders.API.DAL.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Orders.API.DAL.Repositorios
{
    public class OrdenRepositorio : IOrdenRepositorio
    {
        private readonly OrderDbContext _context;

        public OrdenRepositorio(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<List<Orden>> ObtenerTodasLasOrdenesAsync()
        {
            return await _context.Ordenes
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Orden?> ObtenerOrdenPorIdAsync(int id)
        {
            return await _context.Ordenes
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.IdOrden == id);
        }

        public async Task<Orden> AgregarOrdenAsync(Orden orden)
        {
            await _context.Ordenes.AddAsync(orden);

            await _context.SaveChangesAsync();

            return orden;
        }

        public async Task<bool> ActualizarOrdenAsync(Orden orden)
        {
            _context.Ordenes.Update(orden);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarOrdenAsync(int id)
        {
            var orden = await _context.Ordenes.FindAsync(id);

            if (orden == null)
                return false;

            _context.Ordenes.Remove(orden);

            return await _context.SaveChangesAsync() > 0;
        }
    }
}