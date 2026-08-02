using Inventory.API.BLL.DTOs;
using Inventory.API.DAL.Entidades;
using Inventory.API.DAL.Repositorios;

namespace Inventory.API.BLL.Servicios
{
    public class ProductoServicio : IProductoServicio
    {
        private readonly IProductoRepositorio _repositorio;

        public ProductoServicio(IProductoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<bool> AgregarProductoAsync(CrearProductoDTO producto)
        {
            if (!ValidarPrecio(producto.Precio))
                return false;

            if (!ValidarStock(producto.Stock))
                return false;

            var entidadProducto = new Producto
            {
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio,
                Stock = producto.Stock,
                Disponible = producto.Disponible,
                FechaCreacion = DateTime.Now
            };

            return await _repositorio.AgregarProductoAsync(entidadProducto);
        }

        public async Task<bool> ActualizarProductoAsync(ActualizarProductoDTO producto)
        {
            if (!ValidarPrecio(producto.Precio))
                return false;

            var entidadProducto = await _repositorio
                .ObtenerProductoPorIdAsync(producto.IdProducto);

            if (entidadProducto == null)
                return false;

            entidadProducto.Nombre = producto.Nombre;
            entidadProducto.Descripcion = producto.Descripcion;
            entidadProducto.Precio = producto.Precio;
            entidadProducto.Disponible = producto.Disponible;

            return await _repositorio.ActualizarProductoAsync(entidadProducto);
        }

        public async Task<bool> EliminarProductoAsync(int id)
        {
            return await _repositorio.EliminarProductoAsync(id);
        }

        public async Task<ProductoDTO?> ObtenerProductoPorIdAsync(int id)
        {
            var entidad = await _repositorio.ObtenerProductoPorIdAsync(id);

            if (entidad == null)
                return null;

            return new ProductoDTO
            {
                IdProducto = entidad.IdProducto,
                Nombre = entidad.Nombre,
                Descripcion = entidad.Descripcion,
                Precio = entidad.Precio,
                Stock = entidad.Stock,
                Disponible = entidad.Disponible,
                FechaCreacion = entidad.FechaCreacion
            };
        }

        public async Task<List<ProductoDTO>> ObtenerTodosLosProductosAsync()
        {
            var entidades = await _repositorio.ObtenerTodosLosProductosAsync();

            return entidades.Select(p => new ProductoDTO
            {
                IdProducto = p.IdProducto,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                Disponible = p.Disponible,
                FechaCreacion = p.FechaCreacion
            }).ToList();
        }

        public async Task<bool> ActualizarStockAsync(ActualizarStockDTO stockDto)
        {
            var producto = await _repositorio
                .ObtenerProductoPorIdAsync(stockDto.IdProducto);

            if (producto == null)
                return false;

            int nuevoStock = producto.Stock + stockDto.Cantidad;

            if (nuevoStock < 0)
                return false;

            producto.Stock = nuevoStock;

            return await _repositorio.ActualizarProductoAsync(producto);
        }

        public async Task<bool> VerificarStockAsync(int idProducto)
        {
            var producto = await _repositorio
                .ObtenerProductoPorIdAsync(idProducto);

            if (producto == null)
                return false;

            return producto.Disponible && producto.Stock > 0;
        }


        // Métodos auxiliares. No usan _repositorio. No usan propiedades de la clase. Se pueden reutilizar después

        private static bool ValidarPrecio(decimal precio)
        {
            return precio > 0;
        }

        private static bool ValidarStock(int stock)
        {
            return stock >= 0;
        }
    }
}