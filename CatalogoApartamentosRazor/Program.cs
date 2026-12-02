using System.Text.Encodings.Web;
using System.Text.Unicode;
using CatalogoApartamentosRazor.Configuracion;
using CatalogoApartamentosRazor.Services;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

// Escribe tildes y eñes tal cual en el HTML («Catálogo» en lugar de «Cat&#xE1;logo»).
builder.Services.Configure<WebEncoderOptions>(opciones =>
    opciones.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// Cada página es un par: la vista .cshtml y su PageModel .cshtml.cs.
builder.Services.AddRazorPages()
    .AddMvcOptions(opciones =>
    {
        // Mensajes en español cuando un campo del formulario no se puede convertir al tipo de la propiedad.
        var mensajes = opciones.ModelBindingMessageProvider;
        mensajes.SetValueMustNotBeNullAccessor(_ => "Completa este campo.");
        mensajes.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"«{valor}» no es un valor válido para {campo}.");
        mensajes.SetValueMustBeANumberAccessor(campo => $"El campo {campo} debe ser un número.");
    });

// Enlaza las secciones de appsettings.json con clases que se inyectan como IOptions<T>.
// La dirección de la API se valida al arrancar: si falta, el sitio no inicia.
builder.Services.AddOptions<CatalogoApiOptions>()
    .Bind(builder.Configuration.GetSection(CatalogoApiOptions.Seccion))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.Configure<SitioOptions>(builder.Configuration.GetSection(SitioOptions.Seccion));
builder.Services.Configure<CalculadoraOptions>(builder.Configuration.GetSection(CalculadoraOptions.Seccion));

// Registra la clase de servicios. IHttpClientFactory le entrega un HttpClient
// y el contenedor la inyecta en cada PageModel que pida ICatalogoApiService.
builder.Services.AddHttpClient<ICatalogoApiService, CatalogoApiService>();

var app = builder.Build();

// Los precios se escriben en pesos dominicanos (RD$) y los decimales llevan punto.
app.UseRequestLocalization("es-DO");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Las direcciones que no existen muestran la página NoEncontrado con el código 404.
app.UseStatusCodePagesWithReExecute("/NoEncontrado");

app.UseRouting();
app.UseAuthorization();

// Sirve los archivos de wwwroot: CSS, JavaScript e imágenes.
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
