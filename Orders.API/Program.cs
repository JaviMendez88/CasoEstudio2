using Microsoft.EntityFrameworkCore;
using Orders.API.BLL.Servicios;
using Orders.API.BLL.ServicioIntegracion;
using Orders.API.DAL.Data;
using Orders.API.DAL.Repositorios;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

// DbContext
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositorios
builder.Services.AddScoped<IOrdenRepositorio, OrdenRepositorio>();
builder.Services.AddScoped<IDetalleOrdenRepositorio, DetalleOrdenRepositorio>();

// Servicios
builder.Services.AddScoped<IOrdenServicio, OrdenServicio>();
builder.Services.AddScoped<IDetalleOrdenServicio, DetalleOrdenServicio>();

builder.Services.AddHttpClient<IInventarioApiServicio, InventarioApiServicio>(client => {client.BaseAddress = new Uri("https://localhost:7041/");});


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