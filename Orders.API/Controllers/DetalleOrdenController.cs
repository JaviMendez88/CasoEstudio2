using Microsoft.AspNetCore.Mvc;
using Orders.API.BLL.DTOs;
using Orders.API.BLL.Servicios;

namespace Orders.API.Controllers
{
    /// <summary>
    /// Gestión de Detalles de Órdenes
    ///
    /// Permite administrar los productos asociados a una orden.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    [Tags("DetalleOrden")]
    public class DetalleOrdenController : ControllerBase
    {
        private readonly IDetalleOrdenServicio _detalleOrdenServicio;

        public DetalleOrdenController(IDetalleOrdenServicio detalleOrdenServicio)
        {
            _detalleOrdenServicio = detalleOrdenServicio;
        }

        /// <summary>
        /// Obtener todos los detalles de órdenes
        /// </summary>
        [HttpGet(Name = "GetDetallesOrden")]
        [ProducesResponseType(typeof(List<DetalleOrdenDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DetalleOrdenDTO>>> GetDetallesOrden()
        {
            var detalles = await _detalleOrdenServicio.ObtenerTodosLosDetallesAsync();

            return Ok(detalles);
        }

        /// <summary>
        /// Obtener detalle por ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(DetalleOrdenDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DetalleOrdenDTO>> GetDetalleOrden(int id)
        {
            var detalle = await _detalleOrdenServicio.ObtenerDetallePorIdAsync(id);

            if (detalle == null)
            {
                return NotFound(new
                {
                    codigo = "DO01",
                    mensaje = "El detalle de orden no existe."
                });
            }

            return Ok(detalle);
        }

        /// <summary>
        /// Obtener el detalle asociado a una orden específica
        /// </summary>
        [HttpGet("orden/{idOrden}")]
        [ProducesResponseType(typeof(DetalleOrdenDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DetalleOrdenDTO>> GetDetallePorOrden(int idOrden)
        {
            var detalle = await _detalleOrdenServicio.ObtenerDetallePorOrdenIdAsync(idOrden);

            if (detalle == null)
            {
                return NotFound(new
                {
                    codigo = "DO05",
                    mensaje = "No se encontró detalle para la orden indicada."
                });
            }

            return Ok(detalle);
        }

        /// <summary>
        /// Agregar detalle a una orden
        /// </summary>
        [HttpPost(Name = "AgregarDetalleOrden")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> AgregarDetalleOrden(
            [FromBody] DetalleOrdenDTO detalleDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resultado =
                await _detalleOrdenServicio.AgregarDetalleAsync(detalleDto);

            if (!resultado)
            {
                return BadRequest(new
                {
                    codigo = "DO02",
                    mensaje = "No fue posible agregar el detalle de la orden."
                });
            }

            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Actualizar detalle de una orden
        /// </summary>
        [HttpPut(Name = "ActualizarDetalleOrden")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ActualizarDetalleOrden(
            [FromBody] DetalleOrdenDTO detalleDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resultado =
                await _detalleOrdenServicio.ActualizarDetalleAsync(detalleDto);

            if (!resultado)
            {
                return BadRequest(new
                {
                    codigo = "DO03",
                    mensaje = "No fue posible actualizar el detalle de la orden."
                });
            }

            return Ok(new
            {
                mensaje = "Detalle de orden actualizado correctamente."
            });
        }

        /// <summary>
        /// Eliminar detalle de una orden
        /// </summary>
        [HttpDelete("{id}", Name = "EliminarDetalleOrden")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EliminarDetalleOrden(int id)
        {
            var resultado =
                await _detalleOrdenServicio.EliminarDetalleAsync(id);

            if (!resultado)
            {
                return NotFound(new
                {
                    codigo = "DO04",
                    mensaje = "No se encontró el detalle de la orden."
                });
            }

            return Ok(new
            {
                mensaje = "Detalle de orden eliminado correctamente."
            });
        }

    }
}