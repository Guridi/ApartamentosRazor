using System.ComponentModel.DataAnnotations;

namespace CatalogoApartamentosRazor.Models;

// Modelo que se envía y se recibe de /api/apartamentos.
// Display pone el texto de cada <label> y los atributos de validación revisan el formulario
// antes de llamar a la API.
public class Apartamento
{
    public int Id { get; set; }

    [Display(Name = "Número")]
    [Required(ErrorMessage = "Escribe el número del apartamento.")]
    [StringLength(20, ErrorMessage = "El número admite como máximo {1} caracteres.")]
    public string Numero { get; set; } = string.Empty;

    [Display(Name = "Habitaciones")]
    [Range(1, 20, ErrorMessage = "Las habitaciones deben estar entre {1} y {2}.")]
    public int Habitaciones { get; set; } = 1;

    [Display(Name = "Baños")]
    [Range(1, 20, ErrorMessage = "Los baños deben estar entre {1} y {2}.")]
    public int Banos { get; set; } = 1;

    [Display(Name = "Precio (RD$)")]
    [Range(typeof(decimal), "1", "999999999", ErrorMessage = "El precio debe ser mayor que cero.")]
    public decimal Precio { get; set; }

    [Display(Name = "Disponible para la venta")]
    public bool Disponible { get; set; } = true;

    [Display(Name = "Residencial")]
    [Range(1, int.MaxValue, ErrorMessage = "Elige un residencial.")]
    public int ResidencialId { get; set; }
}
