using CasoEstudio2.Services.Inventario;
using CasoEstudio2.Services.Ordenes;

namespace CasoEstudio2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Servicios de consumo de las APIs
            builder.Services.AddHttpClient<IInventarioService, InventarioService>(client =>
            {
                var baseUrl = builder.Configuration["ApiSettings:InventoryApiBaseUrl"]
                    ?? throw new InvalidOperationException("Falta configurar ApiSettings:InventoryApiBaseUrl.");
                client.BaseAddress = new Uri(baseUrl);
            });

            builder.Services.AddHttpClient<IOrdenesService, OrdenesService>(client =>
            {
                var baseUrl = builder.Configuration["ApiSettings:OrdersApiBaseUrl"]
                    ?? throw new InvalidOperationException("Falta configurar ApiSettings:OrdersApiBaseUrl.");
                client.BaseAddress = new Uri(baseUrl);
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}