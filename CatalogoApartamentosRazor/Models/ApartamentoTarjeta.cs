namespace CatalogoApartamentosRazor.Models;

// Datos que necesita la vista parcial _TarjetaApartamento: el apartamento y el nombre de su residencial.
public record ApartamentoTarjeta(Apartamento Apartamento, string NombreResidencial)
{
    // La API devuelve solo el ResidencialId. Aquí se le agrega el nombre a cada apartamento.
    public static List<ApartamentoTarjeta> Combinar(
        IEnumerable<Apartamento> apartamentos,
        IEnumerable<Residencial> residenciales)
    {
        var nombres = residenciales.ToDictionary(residencial => residencial.Id, residencial => residencial.Nombre);

        return apartamentos
            .Select(apartamento => new ApartamentoTarjeta(
                apartamento,
                nombres.GetValueOrDefault(apartamento.ResidencialId, "Residencial sin nombre")))
            .ToList();
    }
}
