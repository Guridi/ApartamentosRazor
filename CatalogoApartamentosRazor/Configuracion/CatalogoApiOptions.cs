using System.ComponentModel.DataAnnotations;

namespace CatalogoApartamentosRazor.Configuracion;

// Sección "CatalogoApi" de appsettings.json: dónde está la Web API y cuánto esperarla.
public class CatalogoApiOptions
{
    public const string Seccion = "CatalogoApi";

    [Required]
    [Url]
    public string BaseUrl { get; set; } = string.Empty;

    [Range(1, 120)]
    public int TiempoEsperaSegundos { get; set; } = 10;
}
