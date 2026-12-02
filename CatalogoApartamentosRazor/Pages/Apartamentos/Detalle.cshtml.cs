using CatalogoApartamentosRazor.Models;
using CatalogoApartamentosRazor.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CatalogoApartamentosRazor.Pages.Apartamentos;

// Detalle de un apartamento: /Apartamentos/Detalle/5. El {id} viene de la ruta declarada en @page.
public class DetalleModel : PageModel
{
    private readonly ICatalogoApiService _catalogo;

    public DetalleModel(ICatalogoApiService catalogo)
    {
        _catalogo = catalogo;
    }

    public Apartamento Apartamento { get; private set; } = new();
    public Residencial? Residencial { get; private set; }
    public IReadOnlyList<ApartamentoTarjeta> Vecinos { get; private set; } = [];
    public string? MensajeError { get; private set; }

    // [TempData] conserva el aviso durante la redirección a otra página.
    [TempData]
    public string? Mensaje { get; set; }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancelacion)
    {
        try
        {
            var apartamento = await _catalogo.ObtenerApartamentoAsync(id, cancelacion);
            if (apartamento is null)
            {
                return NotFound();
            }

            Apartamento = apartamento;

            var consultaResidenciales = _catalogo.ObtenerResidencialesAsync(cancelacion);
            var consultaApartamentos = _catalogo.ObtenerApartamentosAsync(cancelacion);
            await Task.WhenAll(consultaResidenciales, consultaApartamentos);

            var residenciales = consultaResidenciales.Result;
            Residencial = residenciales.FirstOrDefault(residencial => residencial.Id == apartamento.ResidencialId);

            // Hasta tres apartamentos más del mismo residencial.
            var vecinos = consultaApartamentos.Result
                .Where(otro => otro.ResidencialId == apartamento.ResidencialId && otro.Id != apartamento.Id)
                .OrderByDescending(otro => otro.Disponible)
                .ThenBy(otro => otro.Precio)
                .Take(3);
            Vecinos = ApartamentoTarjeta.Combinar(vecinos, residenciales);
        }
        catch (CatalogoApiException error)
        {
            MensajeError = error.Message;
        }

        return Page();
    }

    // Se ejecuta con el formulario que tiene asp-page-handler="Eliminar" (POST ?handler=Eliminar).
    public async Task<IActionResult> OnPostEliminarAsync(int id, string numero, CancellationToken cancelacion)
    {
        try
        {
            bool eliminado = await _catalogo.EliminarApartamentoAsync(id, cancelacion);
            Mensaje = eliminado
                ? $"Se eliminó el apartamento {numero}."
                : "El apartamento ya no existe. Es posible que otra persona lo haya eliminado.";
            return RedirectToPage("Index");
        }
        catch (CatalogoApiException error)
        {
            Mensaje = $"No se pudo eliminar el apartamento: {error.Message}";
            return RedirectToPage(new { id });
        }
    }
}
