using System.Globalization;

namespace CatalogoApartamentosRazor.Utilidades;

// Funciones de formato que usan las vistas con la sintaxis @Formato.Moneda(...).
public static class Formato
{
    private static readonly CultureInfo Dominicana = CultureInfo.GetCultureInfo("es-DO");

    // 4500000 → RD$4,500,000
    public static string Moneda(decimal valor) => valor.ToString("C0", Dominicana);

    // 4500000 → RD$4.5 M (para las cifras de resumen).
    public static string MonedaCorta(decimal valor) =>
        valor >= 1_000_000
            ? "RD$" + (valor / 1_000_000).ToString("0.#", Dominicana) + " M"
            : Moneda(valor);

    // Escribe la cantidad con la palabra en singular o plural: "1 baño", "2 baños".
    public static string Plural(int cantidad, string singular, string plural) =>
        $"{cantidad} {(cantidad == 1 ? singular : plural)}";

    // Número con punto decimal para atributos HTML y JavaScript, sin depender de la cultura.
    public static string Invariante(decimal valor) => valor.ToString(CultureInfo.InvariantCulture);

    // Busca sin distinguir mayúsculas ni tildes: "santiago" encuentra "Santiago" y "cibao" encuentra "Cibao".
    public static bool Contiene(string texto, string buscado) =>
        Dominicana.CompareInfo.IndexOf(texto, buscado, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
}
