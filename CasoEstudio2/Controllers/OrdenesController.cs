using CasoEstudio2.Models.Ordenes;
using CasoEstudio2.Services;
using CasoEstudio2.Services.Inventario;
using CasoEstudio2.Services.Ordenes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CasoEstudio2.Controllers
{
    public class OrdenesController : Controller
    {
        private readonly IOrdenesService _ordenesService;
        private readonly IInventarioService _inventarioService;

        public OrdenesController(
            IOrdenesService ordenesService,
            IInventarioService inventarioService)
        {
            _ordenesService = ordenesService;
            _inventarioService = inventarioService;
        }

        // GET: /Ordenes
        public async Task<IActionResult> Index()
        {
            try
            {
                var ordenes = await _ordenesService.ObtenerOrdenesAsync();
                return View(ordenes);
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
                return View(new List<OrdenViewModel>());
            }
        }

        // GET: /Ordenes/Detalle/5
        public async Task<IActionResult> Detalle(int id)
        {
            try
            {
                var orden = await _ordenesService.ObtenerOrdenPorIdAsync(id);

                if (orden == null)
                {
                    TempData["Error"] = "La orden solicitada no existe.";
                    return RedirectToAction(nameof(Index));
                }

                return View(orden);
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Ordenes/Crear
        public async Task<IActionResult> Crear()
        {
            try
            {
                var modelo = new CrearOrdenViewModel
                {
                    ProductosDisponibles = await ObtenerListaProductosAsync()
                };

                return View(modelo);
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Ordenes/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CrearOrdenViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                modelo.ProductosDisponibles = await ObtenerListaProductosAsync();
                return View(modelo);
            }

            try
            {
                var creada = await _ordenesService.CrearOrdenAsync(modelo);

                if (!creada)
                {
                    ModelState.AddModelError(string.Empty,
                        "No fue posible crear la orden. Verifique que el producto exista, " +
                        "esté disponible y tenga stock suficiente.");
                    modelo.ProductosDisponibles = await ObtenerListaProductosAsync();
                    return View(modelo);
                }

                TempData["Mensaje"] = "Orden creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
                modelo.ProductosDisponibles = await ObtenerListaProductosAsync();
                return View(modelo);
            }
        }

        // POST: /Ordenes/Cancelar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            try
            {
                var cancelada = await _ordenesService.CancelarOrdenAsync(id);

                TempData[cancelada ? "Mensaje" : "Error"] = cancelada
                    ? "Orden cancelada correctamente."
                    : "No fue posible cancelar la orden.";
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Detalle), new { id });
        }

        // POST: /Ordenes/Eliminar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var eliminada = await _ordenesService.EliminarOrdenAsync(id);

                TempData[eliminada ? "Mensaje" : "Error"] = eliminada
                    ? "Orden eliminada correctamente."
                    : "No fue posible eliminar la orden.";
            }
            catch (ApiNoDisponibleException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // Método auxiliar privado: arma la lista de productos para el SELECT del formulario "Crear orden"
        private async Task<List<SelectListItem>> ObtenerListaProductosAsync()
        {
            var productos = await _inventarioService.ObtenerProductosAsync();

            return productos
                .Where(p => p.Disponible && p.Stock > 0)
                .Select(p => new SelectListItem
                {
                    Value = p.IdProducto.ToString(),
                    Text = $"{p.Nombre} (Stock: {p.Stock}, ₡{p.Precio:N2})"
                })
                .ToList();
        }
    }
}