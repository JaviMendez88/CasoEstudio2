using Inventory.API.BLL.DTOs;
using Inventory.API.BLL.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers
{
    /// <summary>
    /// Gestión de Productos
    ///
    /// Controlador encargado de administrar los productos del inventario.
    /// Permite listar, consultar, crear, actualizar y eliminar productos.
    /// También permite actualizar y verificar stock.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    [Tags("Productos")]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoServicio _productoServicio;

        public ProductoController(IProductoServicio productoServicio)
        {
            _productoServicio = productoServicio;
        }

        /// <summary>
        /// Obtener todos los productos
        /// </summary>
        [HttpGet(Name = "GetProductos")]
        [ProducesResponseType(typeof(List<ProductoDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ProductoDTO>>> GetProductos()
        {
            var productos = await _productoServicio.ObtenerTodosLosProductosAsync();

            return Ok(productos);
        }

        /// <summary>
        /// Obtener producto por ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductoDTO>> GetProducto(int id)
        {
            var producto = await _productoServicio.ObtenerProductoPorIdAsync(id);

            if (producto == null)
            {
                return NotFound(new
                {
                    codigo = "P01",
                    mensaje = "Producto no encontrado."
                });
            }

            return Ok(producto);
        }

        /// <summary>
        /// Crear producto
        /// </summary>
        [HttpPost(Name = "AgregarProducto")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> AgregarProducto(
            [FromBody] CrearProductoDTO productoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resultado =
                await _productoServicio.AgregarProductoAsync(productoDto);

            if (!resultado)
            {
                return BadRequest(new
                {
                    codigo = "P02",
                    mensaje = "No se pudo agregar el producto. Verifique las reglas de negocio."
                });
            }

            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Actualizar producto
        /// </summary>
        [HttpPut(Name = "ActualizarProducto")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ActualizarProducto(
            [FromBody] ActualizarProductoDTO productoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resultado =
                await _productoServicio.ActualizarProductoAsync(productoDto);

            if (!resultado)
            {
                return BadRequest(new
                {
                    codigo = "P03",
                    mensaje = "No se pudo actualizar el producto."
                });
            }

            return Ok(new
            {
                mensaje = "Producto actualizado correctamente."
            });
        }

        /// <summary>
        /// Eliminar producto
        /// </summary>
        [HttpDelete("{id}", Name = "EliminarProducto")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            var resultado =
                await _productoServicio.EliminarProductoAsync(id);

            if (!resultado)
            {
                return NotFound(new
                {
                    codigo = "P04",
                    mensaje = "Producto no encontrado."
                });
            }

            return Ok(new
            {
                mensaje = "Producto eliminado correctamente."
            });
        }

        /// <summary>
        /// Actualizar stock de un producto
        /// </summary>
        [HttpPut("actualizar-stock")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ActualizarStock(
            [FromBody] ActualizarStockDTO stockDto)
        {
            var resultado =
                await _productoServicio.ActualizarStockAsync(stockDto);

            if (!resultado)
            {
                return BadRequest(new
                {
                    codigo = "P05",
                    mensaje = "No fue posible actualizar el stock."
                });
            }

            return Ok(new
            {
                mensaje = "Stock actualizado correctamente."
            });
        }

        /// <summary>
        /// Verificar existencia de stock
        /// </summary>
        [HttpGet("verificar-stock/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> VerificarStock(int id)
        {
            var disponible =
                await _productoServicio.VerificarStockAsync(id);

            return Ok(new
            {
                IdProducto = id,
                TieneStock = disponible
            });
        }
    }
}