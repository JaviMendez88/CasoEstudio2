using Orders.API.BLL.DTOs;
using System.Net.Http.Json;

namespace Orders.API.BLL.ServicioIntegracion
{
    public class InventarioApiServicio : IInventarioApiServicio
    {
        private readonly HttpClient _httpClient;

        public InventarioApiServicio(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProductoInventarioDto?> ObtenerProductoAsync(int idProducto)
        {
            return await _httpClient
                .GetFromJsonAsync<ProductoInventarioDto>(
                    $"api/Producto/{idProducto}");
        }

        public async Task<bool> VerificarStockAsync(int idProducto)
        {
            var respuesta = await _httpClient
                .GetAsync($"api/Producto/verificar-stock/{idProducto}");

            return respuesta.IsSuccessStatusCode;
        }

        public async Task<bool> ActualizarStockAsync(int idProducto, int cantidad)
        {
            var request = new
            {
                IdProducto = idProducto,
                Cantidad = cantidad
            };

            var respuesta = await _httpClient.PutAsJsonAsync(
                "api/Producto/actualizar-stock",
                request);

            return respuesta.IsSuccessStatusCode;
        }
    }
}