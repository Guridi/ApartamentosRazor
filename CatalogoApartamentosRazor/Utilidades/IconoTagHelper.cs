using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace CatalogoApartamentosRazor.Utilidades;

// Tag Helper propio: <icono nombre="cama" tamano="18" /> se convierte en un <svg>
// que toma el dibujo de wwwroot/imagenes/iconos.svg.
[HtmlTargetElement("icono", TagStructure = TagStructure.WithoutEndTag)]
public class IconoTagHelper : TagHelper
{
    public string Nombre { get; set; } = string.Empty;

    public int Tamano { get; set; } = 20;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "svg";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.AddClass("icon", HtmlEncoder.Default);
        output.Attributes.SetAttribute("width", Tamano);
        output.Attributes.SetAttribute("height", Tamano);
        output.Attributes.SetAttribute("aria-hidden", "true");
        output.Attributes.SetAttribute("focusable", "false");
        output.Content.SetHtmlContent($"<use href=\"/imagenes/iconos.svg#{HtmlEncoder.Default.Encode(Nombre)}\"></use>");
    }
}
