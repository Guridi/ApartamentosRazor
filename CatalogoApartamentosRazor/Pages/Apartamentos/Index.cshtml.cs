using CatalogoApartamentosRazor.Models;
using CatalogoApartamentosRazor.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CatalogoApartamentosRazor.Pages.Apartamentos;

// Muestra los apartamentos que devuelve la Web API y los filtra según el formulario.
public class IndexModel : PageModel
{
    private readonly ICatalogoApiService _catalogo;

    public IndexModel(ICatalogoApiService catalogo)
    {
        _catalogo = catalogo;
    }

    // Filtros que llegan desde el formulario de Index.cshtml (o desde la búsqueda de la portada).
    // Con SupportsGet = true se leen de la URL: /Apartamentos?ResidencialId=1&Habitaciones=2
    [BindProperty(SupportsGet = true)]
    public int? ResidencialId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? Habitaciones { get; set; }

    [BindProperty(SupportsGet = true)]
    public decimal? PrecioMaximo { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool SoloDisponibles { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Orden { get; set; } = "recientes";

    // Opciones fijas que la vista recorre con @foreach.
    public static readonly decimal[] TopesDePrecio = [4_000_000, 5_000_000, 6_000_000, 8_000_000, 10_000_000];

    public static readonly Dictionary<string, string> Ordenes = new()
    {
        ["recientes"] = "Más recientes",
        ["precio-asc"] = "Precio: menor a mayor",
        ["precio-desc"] = "Precio: mayor a menor",
        ["habitaciones"] = "Más habitaciones",
    };

    public IReadOnlyList<Residencial> Residenciales { get; private set; } = [];
    public IReadOnlyList<ApartamentoTarjeta> Resultados { get; private set; } = [];
    public int Total { get; private set; }
    public string? MensajeError { get; private set; }

    public bool HayFiltros => ResidencialId is not null || Habitaciones is not null || PrecioMaximo is not null || SoloDisponibles;

    public async Task OnGetAsync(CancellationToken cancelacion)
    {
        try
        {
            var consultaResidenciales = _catalogo.ObtenerResidencialesAsync(cancelacion);
            var consultaApartamentos = _catalogo.ObtenerApartamentosAsync(cancelacion);
            await Task.WhenAll(consultaResidenciales, consultaApartamentos);

            Residenciales = consultaResidenciales.Result.OrderBy(residencial => residencial.Nombre).ToList();
            var apartamentos = consultaApartamentos.Result;
            Total = apartamentos.Count;

            var filtrados = apartamentos.AsEnumerable();
            if (ResidencialId is int residencial)
            {
                filtrados = filtrados.Where(apartamento => apartamento.ResidencialId == residencial);
            }
            if (Habitaciones is int minimo)
            {
                filtrados = filtrados.Where(apartamento => apartamento.Habitaciones >= minimo);
            }
            if (PrecioMaximo is decimal tope)
            {
                filtrados = filtrados.Where(apartamento => apartamento.Precio <= tope);
            }
            if (SoloDisponibles)
            {
                filtrados = filtrados.Where(apartamento => apartamento.Disponible);
            }

            filtrados = Orden switch
            {
                "precio-asc" => filtrados.OrderBy(apartamento => apartamento.Precio),
                "precio-desc" => filtrados.OrderByDescending(apartamento => apartamento.Precio),
                "habitaciones" => filtrados.OrderByDescending(apartamento => apartamento.Habitaciones).ThenBy(apartamento => apartamento.Precio),
                _ => filtrados.OrderByDescending(apartamento => apartamento.Id),
            };

            Resultados = ApartamentoTarjeta.Combinar(filtrados, Residenciales);
        }
        catch (CatalogoApiException error)
        {
            MensajeError = error.Message;
        }
    }
}
