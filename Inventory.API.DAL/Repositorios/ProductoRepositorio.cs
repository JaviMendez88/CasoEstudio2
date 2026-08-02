using Inventory.API.DAL.Data;
using Inventory.API.DAL.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.DAL.Repositorios
{
    public class ProductoRepositorio : IProductoRepositorio
    {
        private readonly InventoryDbContext _context;

        public ProductoRepositorio(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Producto>> ObtenerTodosLosProductosAsync()
        {
            return await _context.Productos
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Producto?> ObtenerProductoPorIdAsync(int id)
        {
            return await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == id);
        }

        public async Task<bool> AgregarProductoAsync(Producto producto)
        {
            await _context.Productos.AddAsync(producto);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ActualizarProductoAsync(Producto producto)
        {
            _context.Productos.Update(producto);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarProductoAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
                return false;

            _context.Productos.Remove(producto);

            return await _context.SaveChangesAsync() > 0;
        }
    }
}