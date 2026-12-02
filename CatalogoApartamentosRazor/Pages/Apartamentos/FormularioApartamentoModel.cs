using CatalogoApartamentosRazor.Models;
using CatalogoApartamentosRazor.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CatalogoApartamentosRazor.Pages.Apartamentos;

// Base compartida por Crear y Editar. Ambas páginas usan la vista parcial _FormularioApartamento.
public abstract class FormularioApartamentoModel : PageModel
{
    protected readonly ICatalogoApiService Catalogo;

    protected FormularioApartamentoModel(ICatalogoApiService catalogo)
    {
        Catalogo = catalogo;
    }

    // Del .cshtml al .cshtml.cs: al enviar el formulario (POST), los campos
    // name="Apartamento.Numero", name="Apartamento.Precio"… llenan este objeto.
    [BindProperty]
    public Apartamento Apartamento { get; set; } = new();

    // Opciones del <select> de residenciales, obtenidas de la API.
    public IReadOnlyList<SelectListItem> OpcionesResidencial { get; private set; } = [];

    public string? MensajeError { get; protected set; }

    [TempData]
    public string? Mensaje { get; set; }

    public abstract string Titulo { get; }
    public abstract string TextoBoton { get; }
    public abstract string UrlCancelar { get; }

    protected async Task CargarResidencialesAsync(CancellationToken cancelacion)
    {
        try
        {
            var residenciales = await Catalogo.ObtenerResidencialesAsync(cancelacion);
            OpcionesResidencial = residenciales
                .OrderBy(residencial => residencial.Nombre)
                .Select(residencial => new SelectListItem(residencial.Nombre, residencial.Id.ToString()))
                .ToList();
        }
        catch (CatalogoApiException error)
        {
            MensajeError = error.Message;
        }
    }

    // Vuelve a mostrar el formulario con los valores escritos y los mensajes de error.
    protected async Task<IActionResult> MostrarErroresAsync(CancellationToken cancelacion)
    {
        await CargarResidencialesAsync(cancelacion);
        return Page();
    }
}
