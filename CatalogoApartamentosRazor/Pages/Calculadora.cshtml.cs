using CatalogoApartamentosRazor.Configuracion;
using CatalogoApartamentosRazor.Models;
using CatalogoApartamentosRazor.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace CatalogoApartamentosRazor.Pages;

// Calculadora de cuotas. El servidor entrega los datos iniciales y JavaScript hace los cálculos en el navegador.
public class CalculadoraModel : PageModel
{
    private readonly ICatalogoApiService _catalogo;

    // IOptions<CalculadoraOptions> trae la sección "Calculadora" de appsettings.json.
    public CalculadoraModel(ICatalogoApiService catalogo, IOptions<CalculadoraOptions> opciones)
    {
        _catalogo = catalogo;
        Valores = opciones.Value;
    }

    public CalculadoraOptions Valores { get; }

    // Llega desde el botón "Calcular cuota mensual" del detalle: /Calculadora?ApartamentoId=5
    [BindProperty(SupportsGet = true)]
    public int? ApartamentoId { get; set; }

    public IReadOnlyList<ApartamentoTarjeta> Apartamentos { get; private set; } = [];
    public decimal PrecioInicial { get; private set; } = 5_000_000;
    public string? MensajeError { get; private set; }

    public async Task OnGetAsync(CancellationToken cancelacion)
    {
        try
        {
            var consultaResidenciales = _catalogo.ObtenerResidencialesAsync(cancelacion);
            var consultaApartamentos = _catalogo.ObtenerApartamentosAsync(cancelacion);
            await Task.WhenAll(consultaResidenciales, consultaApartamentos);

            Apartamentos = ApartamentoTarjeta.Combinar(consultaApartamentos.Result, consultaResidenciales.Result)
                .OrderBy(tarjeta => tarjeta.NombreResidencial)
                .ThenBy(tarjeta => tarjeta.Apartamento.Numero)
                .ToList();
        }
        catch (CatalogoApiException error)
        {
            // Sin la API la calculadora sigue funcionando con un precio escrito a mano.
            MensajeError = error.Message;
        }

        var elegido = Apartamentos.FirstOrDefault(tarjeta => tarjeta.Apartamento.Id == ApartamentoId);
        if (elegido is null)
        {
            ApartamentoId = null;
        }
        else
        {
            PrecioInicial = elegido.Apartamento.Precio;
        }
    }
}
