using Inventory.API.BLL.Servicios;
using Inventory.API.DAL.Data;
using Inventory.API.DAL.Repositorios;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace Inventory.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddOpenApi();

            // DbContext
            builder.Services.AddDbContext<InventoryDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            // Repositorios
            builder.Services.AddScoped<IProductoRepositorio, ProductoRepositorio>();

            // Servicios
            builder.Services.AddScoped<IProductoServicio, ProductoServicio>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}