using CatalogoApartamentosRazor.Models;
using CatalogoApartamentosRazor.Services;
using CatalogoApartamentosRazor.Utilidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CatalogoApartamentosRazor.Pages.Residenciales;

// Lista los residenciales que devuelve la API, con un buscador.
public class IndexModel : PageModel
{
    private readonly ICatalogoApiService _catalogo;

    public IndexModel(ICatalogoApiService catalogo)
    {
        _catalogo = catalogo;
    }

    // Del .cshtml al .cshtml.cs: el campo name="Buscar" del formulario llena esta propiedad.
    // SupportsGet permite recibirla también en solicitudes GET (?Buscar=santiago).
    [BindProperty(SupportsGet = true)]
    public string? Buscar { get; set; }

    public IReadOnlyList<ResumenResidencial> Resultados { get; private set; } = [];
    public int Total { get; private set; }
    public string? MensajeError { get; private set; }

    public async Task OnGetAsync(CancellationToken cancelacion)
    {
        try
        {
            var consultaResidenciales = _catalogo.ObtenerResidencialesAsync(cancelacion);
            var consultaApartamentos = _catalogo.ObtenerApartamentosAsync(cancelacion);
            await Task.WhenAll(consultaResidenciales, consultaApartamentos);

            var residenciales = consultaResidenciales.Result;
            var apartamentos = consultaApartamentos.Result;
            Total = residenciales.Count;

            var filtrados = residenciales.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(Buscar))
            {
                string texto = Buscar.Trim();
                filtrados = filtrados.Where(residencial =>
                    Formato.Contiene(residencial.Nombre, texto) ||
                    Formato.Contiene(residencial.Ubicacion, texto) ||
                    Formato.Contiene(residencial.Descripcion, texto));
            }

            // Calcula las cifras de cada residencial con sus apartamentos.
            Resultados = filtrados
                .OrderBy(residencial => residencial.Nombre)
                .Select(residencial =>
                {
                    var suyos = apartamentos.Where(apartamento => apartamento.ResidencialId == residencial.Id).ToList();
                    var libres = suyos.Where(apartamento => apartamento.Disponible).ToList();
                    return new ResumenResidencial(
                        residencial,
                        suyos.Count,
                        libres.Count,
                        libres.Count > 0 ? libres.Min(apartamento => apartamento.Precio) : null);
                })
                .ToList();
        }
        catch (CatalogoApiException error)
        {
            MensajeError = error.Message;
        }
    }
}
