using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CasoEstudio2.Models.Ordenes
{
    public class CrearOrdenViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un producto.")]
        [Display(Name = "Producto")]
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "Debe indicar una cantidad.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        // Se llena en el controlador (GET) para poblar el SELECT. No se envía al API.
        public List<SelectListItem>? ProductosDisponibles { get; set; }
    }
}