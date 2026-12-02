using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CatalogoApartamentosRazor.Pages;

// UseStatusCodePagesWithReExecute muestra esta página cuando una dirección responde 404.
[IgnoreAntiforgeryToken]
public class NoEncontradoModel : PageModel
{
    public void OnGet()
    {
    }
}
