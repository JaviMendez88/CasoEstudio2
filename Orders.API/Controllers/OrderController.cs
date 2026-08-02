using Microsoft.AspNetCore.Mvc;
using Orders.API.BLL.DTOs;
using Orders.API.BLL.Servicios;

namespace Orders.API.Controllers
{
    /// <summary>
    /// Gestión de Órdenes
    ///
    /// Permite administrar las órdenes del sistema.
    /// Incluye operaciones para consultar, crear y cancelar órdenes.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    [Tags("Órdenes")]
    public class OrderController : ControllerBase
    {
        private readonly IOrdenServicio _ordenServicio;

        public OrderController(IOrdenServicio ordenServicio)
        {
            _ordenServicio = ordenServicio;
        }

        /// <summary>
        /// Obtener todas las órdenes
        /// </summary>
        [HttpGet(Name = "GetOrdenes")]
        [ProducesResponseType(typeof(List<OrdenDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<OrdenDTO>>> GetOrdenes()
        {
            var ordenes = await _ordenServicio.ObtenerTodasLasOrdenesAsync();

            return Ok(ordenes);
        }

        /// <summary>
        /// Obtener una orden por ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OrdenDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OrdenDTO>> GetOrden(int id)
        {
            var orden = await _ordenServicio.ObtenerOrdenPorIdAsync(id);

            if (orden == null)
            {
                return NotFound(new
                {
                    codigo = "O01",
                    mensaje = "La orden no existe."
                });
            }

            return Ok(orden);
        }

        /// <summary>
        /// Crear una nueva orden
        /// </summary>
        [HttpPost(Name = "AgregarOrden")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> AgregarOrden(
            [FromBody] CrearOrdenDTO ordenDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resultado = await _ordenServicio.AgregarOrdenAsync(ordenDto);

            if (!resultado)
            {
                return BadRequest(new
                {
                    codigo = "O02",
                    mensaje = "No fue posible crear la orden."
                });
            }

            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Cancelar una orden
        /// </summary>
        [HttpPut("cancelar/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CancelarOrden(int id)
        {
            var resultado = await _ordenServicio.CancelarOrdenAsync(id);

            if (!resultado)
            {
                return NotFound(new
                {
                    codigo = "O03",
                    mensaje = "No fue posible cancelar la orden."
                });
            }

            return Ok(new
            {
                mensaje = "Orden cancelada correctamente."
            });
        }

        /// <summary>
        /// Eliminar una orden
        /// </summary>
        [HttpDelete("{id}", Name = "EliminarOrden")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EliminarOrden(int id)
        {
            var resultado = await _ordenServicio.EliminarOrdenAsync(id);

            if (!resultado)
            {
                return NotFound(new
                {
                    codigo = "O04",
                    mensaje = "No se encontró la orden."
                });
            }

            return Ok(new
            {
                mensaje = "Orden eliminada correctamente."
            });
        }
    }
}