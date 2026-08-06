using Microsoft.EntityFrameworkCore;
using Orders.API.DAL.Data;
using Orders.API.DAL.Entidades;

namespace Orders.API.DAL.Repositorios
{
    public class DetalleOrdenRepositorio : IDetalleOrdenRepositorio
    {
        private readonly OrderDbContext _context;

        public DetalleOrdenRepositorio(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<List<DetalleOrden>> ObtenerTodosLosDetallesAsync()
        {
            return await _context.DetalleOrdenes
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<DetalleOrden?> ObtenerDetallePorIdAsync(int id)
        {
            return await _context.DetalleOrdenes
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdDetalle == id);
        }

        public async Task<bool> AgregarDetalleAsync(DetalleOrden detalleOrden)
        {
            await _context.DetalleOrdenes.AddAsync(detalleOrden);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ActualizarDetalleAsync(DetalleOrden detalleOrden)
        {
            _context.DetalleOrdenes.Update(detalleOrden);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarDetalleAsync(int id)
        {
            var detalle = await _context.DetalleOrdenes.FindAsync(id);

            if (detalle == null)
                return false;

            _context.DetalleOrdenes.Remove(detalle);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<DetalleOrden?> ObtenerDetallePorOrdenIdAsync(int idOrden)
        {
            return await _context.DetalleOrdenes
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdOrden == idOrden);
        }
    }
}