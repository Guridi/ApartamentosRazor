namespace CatalogoApartamentosRazor.Configuracion;

// Sección "Sitio" de appsettings.json. El encabezado y el pie leen estos textos.
public class SitioOptions
{
    public const string Seccion = "Sitio";

    public string Nombre { get; set; } = "Catálogo de Apartamentos";
    public string Eslogan { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Asignatura { get; set; } = string.Empty;

    // "(809) 555-0100" → "8095550100", para el enlace tel: del pie.
    public string TelefonoParaEnlace => new(Telefono.Where(caracter => char.IsDigit(caracter) || caracter == '+').ToArray());
}
