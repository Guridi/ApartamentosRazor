namespace CatalogoApartamentosRazor.Configuracion;

// Sección "Calculadora" de appsettings.json: valores iniciales de la calculadora de cuotas.
public class CalculadoraOptions
{
    public const string Seccion = "Calculadora";

    public decimal TasaInteresAnual { get; set; } = 12.5m;
    public int PlazoAnios { get; set; } = 20;
    public int PorcentajeInicial { get; set; } = 20;
}
