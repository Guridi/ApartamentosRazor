using CatalogoApartamentosRazor.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoApartamentosRazor.Pages.Apartamentos;

// Modifica un apartamento existente con PUT api/apartamentos/{id}.
public class EditarModel : FormularioApartamentoModel
{
    public EditarModel(ICatalogoApiService catalogo) : base(catalogo)
    {
    }

    public override string Titulo => "Editar apartamento";
    public override string TextoBoton => "Guardar cambios";
    public override string UrlCancelar => Url.Page("Detalle", new { id = Apartamento.Id })!;

    // GET: llena el formulario con los datos actuales que devuelve la API.
    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancelacion)
    {
        try
        {
            var apartamento = await Catalogo.ObtenerApartamentoAsync(id, cancelacion);
            if (apartamento is null)
            {
                return NotFound();
            }

            Apartamento = apartamento;
        }
        catch (CatalogoApiException error)
        {
            MensajeError = error.Message;
            return Page();
        }

        await CargarResidencialesAsync(cancelacion);
        return Page();
    }

    // POST: recibe los cambios del formulario y los envía a la API.
    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancelacion)
    {
        // El ID sale de la ruta (/Apartamentos/Editar/5), no del formulario.
        Apartamento.Id = id;

        if (!ModelState.IsValid)
        {
            return await MostrarErroresAsync(cancelacion);
        }

        try
        {
            Apartamento.Numero = Apartamento.Numero.Trim();
            bool actualizado = await Catalogo.ActualizarApartamentoAsync(id, Apartamento, cancelacion);
            if (!actualizado)
            {
                Mensaje = "El apartamento ya no existe. Es posible que otra persona lo haya eliminado.";
                return RedirectToPage("Index");
            }

            Mensaje = $"Se guardaron los cambios del apartamento {Apartamento.Numero}.";
            return RedirectToPage("Detalle", new { id });
        }
        catch (CatalogoApiException error)
        {
            ModelState.AddModelError(string.Empty, error.Message);
            return await MostrarErroresAsync(cancelacion);
        }
    }
}
