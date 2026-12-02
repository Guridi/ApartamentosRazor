namespace CatalogoApartamentosRazor.Services;

// Error con un mensaje que se puede mostrar en pantalla: la API no responde o rechazó los datos.
public class CatalogoApiException : Exception
{
    public CatalogoApiException(string mensaje, Exception? causa = null)
        : base(mensaje, causa)
    {
    }
}
