namespace CatalogoApartamentosRazor.Models;

// Copia del modelo que devuelve la Web API en /api/residenciales.
public class Residencial
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
}
