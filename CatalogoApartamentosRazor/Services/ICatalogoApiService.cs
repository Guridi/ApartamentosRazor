using CatalogoApartamentosRazor.Models;

namespace CatalogoApartamentosRazor.Services;

// Operaciones que las páginas pueden pedir a la Web API.
// Las páginas dependen de esta interfaz y el contenedor de dependencias entrega la implementación.
public interface ICatalogoApiService
{
    Task<IReadOnlyList<Residencial>> ObtenerResidencialesAsync(CancellationToken cancelacion = default);
    Task<IReadOnlyList<Apartamento>> ObtenerApartamentosAsync(CancellationToken cancelacion = default);
    Task<Apartamento?> ObtenerApartamentoAsync(int id, CancellationToken cancelacion = default);
    Task<Apartamento> CrearApartamentoAsync(Apartamento apartamento, CancellationToken cancelacion = default);
    Task<bool> ActualizarApartamentoAsync(int id, Apartamento apartamento, CancellationToken cancelacion = default);
    Task<bool> EliminarApartamentoAsync(int id, CancellationToken cancelacion = default);
}
