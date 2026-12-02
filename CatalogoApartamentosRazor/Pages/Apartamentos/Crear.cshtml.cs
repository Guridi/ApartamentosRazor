using CatalogoApartamentosRazor.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoApartamentosRazor.Pages.Apartamentos;

// Registra un apartamento nuevo con POST api/apartamentos.
public class CrearModel : FormularioApartamentoModel
{
    public CrearModel(ICatalogoApiService catalogo) : base(catalogo)
    {
    }

    public override string Titulo => "Nuevo apartamento";
    public override string TextoBoton => "Registrar apartamento";
    public override string UrlCancelar => Url.Page("Index")!;

    public async Task OnGetAsync(CancellationToken cancelacion)
    {
        await CargarResidencialesAsync(cancelacion);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancelacion)
    {
        // ModelState revisa los atributos de validación del modelo Apartamento.
        if (!ModelState.IsValid)
        {
            return await MostrarErroresAsync(cancelacion);
        }

        try
        {
            Apartamento.Numero = Apartamento.Numero.Trim();
            var creado = await Catalogo.CrearApartamentoAsync(Apartamento, cancelacion);

            Mensaje = $"Se registró el apartamento {creado.Numero}.";
            return RedirectToPage("Detalle", new { id = creado.Id });
        }
        catch (CatalogoApiException error)
        {
            // El mensaje de la API aparece en el resumen de validación del formulario.
            ModelState.AddModelError(string.Empty, error.Message);
            return await MostrarErroresAsync(cancelacion);
        }
    }
}
