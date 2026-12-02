namespace CatalogoApartamentosRazor.Models;

// Un residencial con las cifras de sus apartamentos, calculadas en la página Residenciales.
public record ResumenResidencial(Residencial Residencial, int Apartamentos, int Disponibles, decimal? PrecioDesde);
