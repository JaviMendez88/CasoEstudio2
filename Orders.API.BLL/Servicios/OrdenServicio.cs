using Orders.API.BLL.Constantes;
using Orders.API.BLL.DTOs;
using Orders.API.DAL.Entidades;
using Orders.API.DAL.Repositorios;
using Orders.API.BLL.ServicioIntegracion;

namespace Orders.API.BLL.Servicios
{
    public class OrdenServicio : IOrdenServicio
    {
        private readonly IOrdenRepositorio _repositorio;
        private readonly IInventarioApiServicio _inventarioApiServicio;
        private readonly IDetalleOrdenRepositorio _detalleRepositorio;

        public OrdenServicio(
            IOrdenRepositorio repositorio,
            IInventarioApiServicio inventarioApiServicio,
            IDetalleOrdenRepositorio detalleRepositorio)
        {
            _repositorio = repositorio;
            _inventarioApiServicio = inventarioApiServicio;
            _detalleRepositorio = detalleRepositorio;
        }

        public async Task<bool> AgregarOrdenAsync(CrearOrdenDTO orden)
        {
            var producto =
                await _inventarioApiServicio.ObtenerProductoAsync(
                    orden.IdProducto);

            // Regla #1
            // El producto debe existir

            if (producto == null)
                return false;

            // Regla #2
            // El producto debe estar disponible

            if (!producto.Disponible)
                return false;

            // Regla #3
            // Debe existir stock suficiente

            if (producto.Stock < orden.Cantidad)
                return false;

            // Crear Orden

            var entidadOrden = new Orden
            {
                FechaOrden = DateTime.Now,
                Estado = ReglasDeNegocio.ESTADO_ORDEN_ACTIVA,
                Total = producto.Precio * orden.Cantidad
            };

            var ordenCreada =
                await _repositorio.AgregarOrdenAsync(entidadOrden);

            // Crear Detalle de Orden

            var detalleOrden = new DetalleOrden
            {
                IdOrden = ordenCreada.IdOrden,
                IdProducto = orden.IdProducto,
                Cantidad = orden.Cantidad,
                PrecioUnitario = producto.Precio,
                SubTotal = producto.Precio * orden.Cantidad
            };

            bool detalleCreado =
                await _detalleRepositorio.AgregarDetalleAsync(detalleOrden);

            if (!detalleCreado)
                return false;

            // Descontar Inventario

            bool stockActualizado =
                await _inventarioApiServicio.ActualizarStockAsync(
                    orden.IdProducto,
                    -orden.Cantidad);

            if (!stockActualizado)
                return false;

            return true;
        }

        public async Task<bool> CancelarOrdenAsync(int id)
        {
            var orden = await _repositorio.ObtenerOrdenPorIdAsync(id);

            if (orden == null)
                return false;

            if (orden.Estado == ReglasDeNegocio.ESTADO_ORDEN_CANCELADA)
                return false;

            orden.Estado = ReglasDeNegocio.ESTADO_ORDEN_CANCELADA;

            return await _repositorio.ActualizarOrdenAsync(orden);
        }

        public async Task<bool> EliminarOrdenAsync(int id)
        {
            return await _repositorio.EliminarOrdenAsync(id);
        }

        public async Task<OrdenDTO?> ObtenerOrdenPorIdAsync(int id)
        {
            var entidad = await _repositorio.ObtenerOrdenPorIdAsync(id);

            if (entidad == null)
                return null;

            return new OrdenDTO
            {
                IdOrden = entidad.IdOrden,
                FechaOrden = entidad.FechaOrden,
                Estado = entidad.Estado,
                Total = entidad.Total
            };
        }

        public async Task<List<OrdenDTO>> ObtenerTodasLasOrdenesAsync()
        {
            var entidades = await _repositorio.ObtenerTodasLasOrdenesAsync();

            return entidades.Select(o => new OrdenDTO
            {
                IdOrden = o.IdOrden,
                FechaOrden = o.FechaOrden,
                Estado = o.Estado,
                Total = o.Total
            }).ToList();
        }
    }
}