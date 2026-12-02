using CatalogoApartamentosRazor.Configuracion;
using CatalogoApartamentosRazor.Models;
using CatalogoApartamentosRazor.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace CatalogoApartamentosRazor.Pages;

// Landing page. Las propiedades públicas de esta clase son las que lee Index.cshtml con @Model.
public class IndexModel : PageModel
{
    private readonly ICatalogoApiService _catalogo;

    // El contenedor de dependencias entrega la clase de servicios y la sección "Sitio" de appsettings.json.
    public IndexModel(ICatalogoApiService catalogo, IOptions<SitioOptions> sitio)
    {
        _catalogo = catalogo;
        Eslogan = sitio.Value.Eslogan;
    }

    public string Eslogan { get; }
    public IReadOnlyList<Residencial> Residenciales { get; private set; } = [];
    public IReadOnlyList<ApartamentoTarjeta> Destacados { get; private set; } = [];
    public int TotalApartamentos { get; private set; }
    public int Disponibles { get; private set; }
    public decimal? PrecioDesde { get; private set; }
    public string? MensajeError { get; private set; }

    public async Task OnGetAsync(CancellationToken cancelacion)
    {
        try
        {
            // Las dos consultas a la API se envían al mismo tiempo.
            var consultaResidenciales = _catalogo.ObtenerResidencialesAsync(cancelacion);
            var consultaApartamentos = _catalogo.ObtenerApartamentosAsync(cancelacion);
            await Task.WhenAll(consultaResidenciales, consultaApartamentos);

            Residenciales = consultaResidenciales.Result;
            var apartamentos = consultaApartamentos.Result;
            var libres = apartamentos.Where(apartamento => apartamento.Disponible).ToList();

            TotalApartamentos = apartamentos.Count;
            Disponibles = libres.Count;
            PrecioDesde = libres.Count > 0 ? libres.Min(apartamento => apartamento.Precio) : null;

            // Los tres apartamentos disponibles registrados más recientemente.
            Destacados = ApartamentoTarjeta.Combinar(libres.OrderByDescending(apartamento => apartamento.Id).Take(3), Residenciales);
        }
        catch (CatalogoApiException error)
        {
            MensajeError = error.Message;
        }
    }
}
