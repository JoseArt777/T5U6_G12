using System.ComponentModel.DataAnnotations;

namespace PideYa.Web.Models;

public class CrearPedidoVm
{
    [Required(ErrorMessage = "El carné es obligatorio.")]
    [StringLength(20, MinimumLength = 4, ErrorMessage = "Ingresa un carné válido (4 a 20 caracteres).")]
    [Display(Name = "Carné")]
    public string Carne { get; set; } = "202000001";

    [Required(ErrorMessage = "Selecciona un producto del menú.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un producto válido.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Required(ErrorMessage = "La cantidad es obligatoria.")]
    [Range(1, 10, ErrorMessage = "Entre 1 y 10 unidades.")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; } = 1;
}
