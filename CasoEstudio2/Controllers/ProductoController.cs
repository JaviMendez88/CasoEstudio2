using CasoEstudio2.Models.Productos;
using CasoEstudio2.Services;
using CasoEstudio2.Services.Inventario;
using Microsoft.AspNetCore.Mvc;

namespace CasoEstudio2.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IInventarioService _inventarioService;

        public ProductosController(IInventarioService inventarioService)
        {
            _inventarioService = inventarioService;
        }

        
        public async Task<IActionResult> Index()
        {
            try
            {
                var productos = await _inventarioService.ObtenerProductosAsync();
                return View(productos);
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
                return View(new List<ProductoViewModel>());
            }
        }


        public async Task<IActionResult> Detalle(int id)
        {
            try
            {
                var producto = await _inventarioService.ObtenerProductoPorIdAsync(id);

                if (producto == null)
                {
                    TempData["Error"] = "El producto solicitado no existe.";
                    return RedirectToAction(nameof(Index));
                }

                return View(producto);
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        
        public IActionResult Crear()
        {
            return View(new CrearProductoViewModel());
        }

        // POST: /Productos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CrearProductoViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                var creado = await _inventarioService.CrearProductoAsync(modelo);

                if (!creado)
                {
                    ModelState.AddModelError(string.Empty,
                        "No fue posible crear el producto. Verifique los datos ingresados.");
                    return View(modelo);
                }

                TempData["Mensaje"] = "Producto creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
                return View(modelo);
            }
        }

        
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var producto = await _inventarioService.ObtenerProductoPorIdAsync(id);

                if (producto == null)
                {
                    TempData["Error"] = "El producto solicitado no existe.";
                    return RedirectToAction(nameof(Index));
                }

                var modelo = new EditarProductoViewModel
                {
                    IdProducto = producto.IdProducto,
                    Nombre = producto.Nombre,
                    Descripcion = producto.Descripcion,
                    Precio = producto.Precio,
                    Disponible = producto.Disponible
                };

                return View(modelo);
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(EditarProductoViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                var actualizado = await _inventarioService.ActualizarProductoAsync(modelo);

                if (!actualizado)
                {
                    ModelState.AddModelError(string.Empty,
                        "No fue posible actualizar el producto.");
                    return View(modelo);
                }

                TempData["Mensaje"] = "Producto actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
                return View(modelo);
            }
        }


        public async Task<IActionResult> ActualizarStock(int id)
        {
            try
            {
                var producto = await _inventarioService.ObtenerProductoPorIdAsync(id);

                if (producto == null)
                {
                    TempData["Error"] = "El producto solicitado no existe.";
                    return RedirectToAction(nameof(Index));
                }

                var modelo = new ActualizarStockViewModel
                {
                    IdProducto = producto.IdProducto,
                    NombreProducto = producto.Nombre,
                    StockActual = producto.Stock
                };

                return View(modelo);
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarStock(ActualizarStockViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                var actualizado = await _inventarioService
                    .ActualizarStockAsync(modelo.IdProducto, modelo.Cantidad);

                if (!actualizado)
                {
                    ModelState.AddModelError(nameof(modelo.Cantidad),
                        "No fue posible actualizar el stock. Verifique que la cantidad no deje el stock en negativo.");
                    return View(modelo);
                }

                TempData["Mensaje"] = "Stock actualizado correctamente.";
                return RedirectToAction(nameof(Detalle), new { id = modelo.IdProducto });
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
                return View(modelo);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var eliminado = await _inventarioService.EliminarProductoAsync(id);

                TempData[eliminado ? "Mensaje" : "Error"] = eliminado
                    ? "Producto eliminado correctamente."
                    : "No fue posible eliminar el producto.";
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}