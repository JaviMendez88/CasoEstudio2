using System.ComponentModel.DataAnnotations;

namespace CasoEstudio2.Models.Productos
{
    public class ActualizarStockViewModel
    {
        [Required]
        public int IdProducto { get; set; }

        // Nombre del producto sólo para referencia visual en la vista
        public string NombreProducto { get; set; } = string.Empty;

        // Stock actual sólo para referencia visual en la vista
        public int StockActual { get; set; }

        [Required(ErrorMessage = "Debe indicar una cantidad.")]
        [Display(Name = "Cantidad a sumar/restar")]
        public int Cantidad { get; set; }
    }
}