using Orders.API.BLL.DTOs;
using Orders.API.DAL.Entidades;
using Orders.API.DAL.Repositorios;

namespace Orders.API.BLL.Servicios
{
    public class DetalleOrdenServicio : IDetalleOrdenServicio
    {
        private readonly IDetalleOrdenRepositorio _repositorio;

        public DetalleOrdenServicio(IDetalleOrdenRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<bool> AgregarDetalleAsync(DetalleOrdenDTO detalle)
        {
            if (!ValidarCantidad(detalle.Cantidad))
                return false;

            if (!ValidarPrecio(detalle.PrecioUnitario))
                return false;

            var entidadDetalle = new DetalleOrden
            {
                IdOrden = detalle.IdOrden,
                IdProducto = detalle.IdProducto,
                Cantidad = detalle.Cantidad,
                PrecioUnitario = detalle.PrecioUnitario,
                SubTotal = detalle.SubTotal
            };

            return await _repositorio.AgregarDetalleAsync(entidadDetalle);
        }

        public async Task<bool> ActualizarDetalleAsync(DetalleOrdenDTO detalle)
        {
            if (!ValidarCantidad(detalle.Cantidad))
                return false;

            if (!ValidarPrecio(detalle.PrecioUnitario))
                return false;

            var entidadDetalle =
                await _repositorio.ObtenerDetallePorIdAsync(detalle.IdDetalle);

            if (entidadDetalle == null)
                return false;

            entidadDetalle.Cantidad = detalle.Cantidad;
            entidadDetalle.PrecioUnitario = detalle.PrecioUnitario;
            entidadDetalle.SubTotal = detalle.SubTotal;

            return await _repositorio.ActualizarDetalleAsync(entidadDetalle);
        }

        public async Task<bool> EliminarDetalleAsync(int id)
        {
            return await _repositorio.EliminarDetalleAsync(id);
        }

        public async Task<DetalleOrdenDTO?> ObtenerDetallePorIdAsync(int id)
        {
            var entidad = await _repositorio.ObtenerDetallePorIdAsync(id);

            if (entidad == null)
                return null;

            return new DetalleOrdenDTO
            {
                IdDetalle = entidad.IdDetalle,
                IdOrden = entidad.IdOrden,
                IdProducto = entidad.IdProducto,
                Cantidad = entidad.Cantidad,
                PrecioUnitario = entidad.PrecioUnitario,
                SubTotal = entidad.SubTotal
            };
        }

        public async Task<List<DetalleOrdenDTO>> ObtenerTodosLosDetallesAsync()
        {
            var entidades = await _repositorio.ObtenerTodosLosDetallesAsync();

            return entidades.Select(d => new DetalleOrdenDTO
            {
                IdDetalle = d.IdDetalle,
                IdOrden = d.IdOrden,
                IdProducto = d.IdProducto,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                SubTotal = d.SubTotal
            }).ToList();
        }

        private static bool ValidarCantidad(int cantidad)
        {
            return cantidad > 0;
        }

        private static bool ValidarPrecio(decimal precio)
        {
            return precio > 0;
        }

        public async Task<DetalleOrdenDTO?> ObtenerDetallePorOrdenIdAsync(int idOrden)
        {
            var entidad = await _repositorio.ObtenerDetallePorOrdenIdAsync(idOrden);

            if (entidad == null)
                return null;

            return new DetalleOrdenDTO
            {
                IdDetalle = entidad.IdDetalle,
                IdOrden = entidad.IdOrden,
                IdProducto = entidad.IdProducto,
                Cantidad = entidad.Cantidad,
                PrecioUnitario = entidad.PrecioUnitario,
                SubTotal = entidad.SubTotal
            };
        }
    }
}