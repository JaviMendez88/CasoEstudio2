using CasoEstudio2.Models.Ordenes;
using CasoEstudio2.Services.Inventario;
using System.Net;
using System.Net.Http.Json;

namespace CasoEstudio2.Services.Ordenes
{
    public class OrdenesService : IOrdenesService
    {
        private const string NombreApi = "el API de Órdenes";

        private readonly HttpClient _httpClient;
        private readonly IInventarioService _inventarioService;

        public OrdenesService(HttpClient httpClient, IInventarioService inventarioService)
        {
            _httpClient = httpClient;
            _inventarioService = inventarioService;
        }

        public async Task<List<OrdenViewModel>> ObtenerOrdenesAsync()
        {
            try
            {
                var ordenes = await _httpClient
                    .GetFromJsonAsync<List<OrdenViewModel>>("api/Order");

                return ordenes ?? new List<OrdenViewModel>();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        public async Task<DetalleOrdenViewModel?> ObtenerOrdenPorIdAsync(int id)
        {
            try
            {
                // 1) Traer header de la Orden (sin detalle de línea de producto)
                var respuestaOrden = await _httpClient.GetAsync($"api/Order/{id}");

                if (respuestaOrden.StatusCode == HttpStatusCode.NotFound)
                    return null;

                respuestaOrden.EnsureSuccessStatusCode();

                var orden = await respuestaOrden.Content
                    .ReadFromJsonAsync<OrdenDto>();

                if (orden == null)
                    return null;

                // 2) Traer el detalle de línea de producto de la Orden
                var respuestaDetalle = await _httpClient
                    .GetAsync($"api/DetalleOrden/orden/{id}");

                DetalleDto? detalle = null;

                if (respuestaDetalle.IsSuccessStatusCode)
                {
                    detalle = await respuestaDetalle.Content
                        .ReadFromJsonAsync<DetalleDto>();
                }

                // 3) Nombre del producto
                string nombreProducto = "(producto no disponible)";

                if (detalle != null)
                {
                    var producto = await _inventarioService
                        .ObtenerProductoPorIdAsync(detalle.IdProducto);

                    if (producto != null)
                        nombreProducto = producto.Nombre;
                }

                return new DetalleOrdenViewModel
                {
                    IdOrden = orden.IdOrden,
                    FechaOrden = orden.FechaOrden,
                    Estado = orden.Estado,
                    Total = orden.Total,
                    IdProducto = detalle?.IdProducto ?? 0,
                    NombreProducto = nombreProducto,
                    Cantidad = detalle?.Cantidad ?? 0,
                    PrecioUnitario = detalle?.PrecioUnitario ?? 0,
                    SubTotal = detalle?.SubTotal ?? 0
                };
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        public async Task<bool> CrearOrdenAsync(CrearOrdenViewModel orden)
        {
            try
            {
                var payload = new
                {
                    orden.IdProducto,
                    orden.Cantidad
                };

                var respuesta = await _httpClient.PostAsJsonAsync("api/Order", payload);

                return respuesta.IsSuccessStatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        public async Task<bool> CancelarOrdenAsync(int id)
        {
            try
            {
                var respuesta = await _httpClient
                    .PutAsync($"api/Order/cancelar/{id}", null);

                return respuesta.IsSuccessStatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        public async Task<bool> EliminarOrdenAsync(int id)
        {
            try
            {
                var respuesta = await _httpClient.DeleteAsync($"api/Order/{id}");

                return respuesta.IsSuccessStatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        // ---- DTOs privados solo para deserializar las respuestas crudas de Orders.API ----
        // No son ViewModels públicos sólo mapean el JSON de la API antes de componer el DetalleOrdenViewModel como final.

        private class OrdenDto
        {
            public int IdOrden { get; set; }
            public DateTime FechaOrden { get; set; }
            public string Estado { get; set; } = string.Empty;
            public decimal Total { get; set; }
        }

        private class DetalleDto
        {
            public int IdDetalle { get; set; }
            public int IdOrden { get; set; }
            public int IdProducto { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal SubTotal { get; set; }
        }
    }
}