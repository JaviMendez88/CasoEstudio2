using CasoEstudio2.Models.Productos;
using System.Net.Http.Json;

namespace CasoEstudio2.Services.Inventario
{
    public class InventarioService : IInventarioService
    {
        private const string NombreApi = "el API de Inventarios";

        private readonly HttpClient _httpClient;

        public InventarioService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ProductoViewModel>> ObtenerProductosAsync()
        {
            try
            {
                var productos = await _httpClient
                    .GetFromJsonAsync<List<ProductoViewModel>>("api/Producto");

                return productos ?? new List<ProductoViewModel>();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        public async Task<ProductoViewModel?> ObtenerProductoPorIdAsync(int id)
        {
            try
            {
                var respuesta = await _httpClient.GetAsync($"api/Producto/{id}");

                if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;

                respuesta.EnsureSuccessStatusCode();

                return await respuesta.Content.ReadFromJsonAsync<ProductoViewModel>();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        public async Task<bool> CrearProductoAsync(CrearProductoViewModel producto)
        {
            try
            {
                var payload = new
                {
                    producto.Nombre,
                    producto.Descripcion,
                    producto.Precio,
                    producto.Stock,
                    producto.Disponible
                };

                var respuesta = await _httpClient.PostAsJsonAsync("api/Producto", payload);

                return respuesta.IsSuccessStatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        public async Task<bool> ActualizarProductoAsync(EditarProductoViewModel producto)
        {
            try
            {
                var payload = new
                {
                    producto.IdProducto,
                    producto.Nombre,
                    producto.Descripcion,
                    producto.Precio,
                    producto.Disponible
                };

                var respuesta = await _httpClient.PutAsJsonAsync("api/Producto", payload);

                return respuesta.IsSuccessStatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        public async Task<bool> EliminarProductoAsync(int id)
        {
            try
            {
                var respuesta = await _httpClient.DeleteAsync($"api/Producto/{id}");

                return respuesta.IsSuccessStatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        public async Task<bool> ActualizarStockAsync(int idProducto, int cantidad)
        {
            try
            {
                var payload = new
                {
                    IdProducto = idProducto,
                    Cantidad = cantidad
                };

                var respuesta = await _httpClient
                    .PutAsJsonAsync("api/Producto/actualizar-stock", payload);

                return respuesta.IsSuccessStatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        public async Task<bool> VerificarStockAsync(int idProducto)
        {
            try
            {
                var respuesta = await _httpClient
                    .GetAsync($"api/Producto/verificar-stock/{idProducto}");

                if (!respuesta.IsSuccessStatusCode)
                    return false;

                var resultado = await respuesta.Content
                    .ReadFromJsonAsync<VerificarStockRespuesta>();

                return resultado?.TieneStock ?? false;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new ApiNoDisponibleException(NombreApi, ex);
            }
        }

        // Clase auxiliar privada
        // Endpoint devuelve un objeto anónimo { IdProducto, TieneStock }
        private class VerificarStockRespuesta
        {
            public int IdProducto { get; set; }
            public bool TieneStock { get; set; }
        }
    }
}