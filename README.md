# Catálogo de Apartamentos · Razor Pages

Evaluación final de Programación Web II. Es un sitio web hecho con Razor Pages que muestra residenciales y apartamentos de República Dominicana. Los datos vienen de una Web API en ASP.NET Core incluida en este repositorio.

| Carpeta | Contenido |
|---|---|
| `CatalogoApartamentosRazor` | Sitio web con Razor Pages. |
| `CatalogoApartamentosAPI` | Web API en ASP.NET Core con residenciales y apartamentos. Usa SQL Server o un catálogo de demostración en memoria. |

## Cómo ejecutarlo con Docker

Con Docker no hace falta instalar .NET. Desde la carpeta que contiene este archivo:

```bash
docker compose up -d --build
```

| Dirección | Qué es |
|---|---|
| [http://localhost:5180](http://localhost:5180) | Sitio Razor Pages |
| [http://localhost:5143/swagger](http://localhost:5143/swagger) | Documentación de la Web API |

La API usa el catálogo de demostración: al reiniciarla se restauran los datos de ejemplo. Dentro de Docker la variable `CatalogoApi__BaseUrl` reemplaza la dirección de `appsettings.json` para llegar al contenedor `api`.

| Comando | Para qué |
|---|---|
| `docker compose logs -f razor` | Ver las solicitudes que el sitio envía a la API. |
| `docker compose stop api` y `docker compose start api` | Detener e iniciar solo la API. |
| `docker compose up -d --build` | Reconstruir después de cambiar el código. |
| `docker compose down` | Detener y eliminar los contenedores. |

## Cómo ejecutarlo en Windows sin Docker

Necesitas el SDK de .NET 10. Abre dos terminales en la carpeta que contiene este archivo.

**Terminal 1** · La Web API:

```powershell
dotnet run --project .\CatalogoApartamentosAPI --launch-profile Demostracion
```

**Terminal 2** · El sitio Razor Pages:

```powershell
dotnet run --project .\CatalogoApartamentosRazor
```

Abre [http://localhost:5180](http://localhost:5180). El sitio busca la API en la dirección de `CatalogoApi:BaseUrl` de `CatalogoApartamentosRazor/appsettings.json`.

En Visual Studio abre `CatalogoApartamentos.slnx`, pulsa con el botón derecho sobre la solución, elige **Configurar proyectos de inicio** y marca **Varios proyectos de inicio** con los dos proyectos en **Iniciar**.

## Páginas

| Ruta | Página | Qué hace |
|---|---|---|
| `/` | `Pages/Index` | Landing page con búsqueda rápida, cifras del catálogo y apartamentos destacados. |
| `/Residenciales` | `Pages/Residenciales/Index` | Residenciales con sus cifras y un buscador que no distingue mayúsculas ni tildes. |
| `/Apartamentos` | `Pages/Apartamentos/Index` | Listado de la API con filtros por residencial, habitaciones, precio y disponibilidad. |
| `/Apartamentos/Detalle/{id}` | `Pages/Apartamentos/Detalle` | Detalle de un apartamento, con botones para editar, eliminar y calcular la cuota. |
| `/Apartamentos/Crear` | `Pages/Apartamentos/Crear` | Formulario que registra un apartamento (POST a la API). |
| `/Apartamentos/Editar/{id}` | `Pages/Apartamentos/Editar` | Formulario que modifica un apartamento (PUT a la API). |
| `/Calculadora` | `Pages/Calculadora` | Calculadora de cuotas hecha en JavaScript, con tabla de amortización. |
| Cualquier otra | `Pages/NoEncontrado` | Página 404 personalizada. |

## Rúbrica

Las rutas de esta tabla son relativas a `CatalogoApartamentosRazor`.

| Requisito | Dónde se comprueba |
|---|---|
| Landing page | `Pages/Index.cshtml`: portada con imagen, búsqueda rápida, cifras y apartamentos destacados que vienen de la API. |
| Tres páginas adicionales | Residenciales, Apartamentos, Detalle, Crear, Editar y Calculadora. Ver la tabla anterior. |
| Sintaxis Razor | `@foreach`, `@for`, `@if`/`else`, `@(…)`, bloques `@{ }`, `@section Scripts`, `@inject` y comentarios `@* *@`. `_Fachada.cshtml` dibuja las ventanas del edificio con un `@for`, y `_Encabezado.cshtml` define una función local para marcar el enlace activo. Tag Helpers: `asp-page`, `asp-route-*`, `asp-for`, `asp-items`, `asp-page-handler`, `asp-validation-for`, `<partial>` y uno propio, `<icono>` (`Utilidades/IconoTagHelper.cs`). |
| Propiedades del `.cshtml.cs` al `.cshtml` | Las propiedades públicas del PageModel se leen con `@Model`. Por ejemplo, `IndexModel` calcula `Disponibles`, `PrecioDesde` y `Destacados`, e `Index.cshtml` los muestra. `CalculadoraModel.Valores` llega a los atributos `data-*` que lee JavaScript. |
| Propiedades del `.cshtml` al `.cshtml.cs` | **POST:** `[BindProperty] Apartamento` en `Pages/Apartamentos/FormularioApartamentoModel.cs`. Los campos `asp-for="Apartamento.Numero"`, `Apartamento.Precio`… del formulario llenan el objeto. **GET:** `[BindProperty(SupportsGet = true)]` en los filtros de `Apartamentos/Index.cshtml.cs` y en `Buscar` de `Residenciales/Index.cshtml.cs`. **Handler:** el formulario de eliminar envía `numero` y el `id` de la ruta a `OnPostEliminarAsync(int id, string numero)`. |
| Elementos estáticos | `wwwroot/css/site.css`, `wwwroot/js/site.js`, `formulario.js` y `calculadora.js`, y las imágenes `wwwroot/imagenes/hero.svg`, `logo.svg` e `iconos.svg`, más `favicon.svg`. |
| Página que llama funciones de JavaScript | `Calculadora.cshtml` usa `calcularCuota`, `generarAmortizacion` y `actualizarCalculadora` (`calculadora.js`). El botón **Restablecer valores** llama a `restablecerCalculadora()` con `onclick`. También Detalle (`onsubmit="return confirmarEliminacion(this)"`) y Crear/Editar (`actualizarVistaPrevia` en `formulario.js`). |
| Header y footer personalizados | `Pages/Shared/_Encabezado.cshtml` y `Pages/Shared/_PiePagina.cshtml`, incluidos en `_Layout.cshtml` con `<partial>`. Toman el nombre, el eslogan y los datos de contacto de `appsettings.json` con `@inject IOptions<SitioOptions>`. El encabezado tiene un botón de tema claro y oscuro. |
| Barra de navegación | `_Encabezado.cshtml`. Marca la sección activa con `aria-current` y en el móvil se convierte en un menú desplegable (`alternarMenu` en `site.js`). |
| `Program.cs` y `appsettings.json` | `Program.cs` registra Razor Pages con mensajes de validación en español, enlaza las secciones `CatalogoApi`, `Sitio` y `Calculadora` (la primera se valida al arrancar), registra el HttpClient del servicio, fija la cultura `es-DO`, configura las páginas de error y 404 y sirve los archivos estáticos. `appsettings.json` contiene la dirección de la API, el tiempo de espera, los textos del sitio y los valores de la calculadora. |
| Conexión con una Web API en ASP.NET Core | Consume `CatalogoApartamentosAPI` con GET, POST, PUT y DELETE sobre `/api/residenciales` y `/api/apartamentos`. |
| Clase de servicios | `Services/CatalogoApiService.cs`, que implementa `Services/ICatalogoApiService.cs`. Convierte los errores de red y las respuestas 400 y 404 en mensajes que se pueden mostrar (`CatalogoApiException`). |
| Inyección de dependencias | `builder.Services.AddHttpClient<ICatalogoApiService, CatalogoApiService>()` en `Program.cs`. Cada PageModel recibe `ICatalogoApiService` en el constructor. El servicio recibe `IOptions<CatalogoApiOptions>` para leer la dirección de la API. `IndexModel` recibe `IOptions<SitioOptions>`, `CalculadoraModel` recibe `IOptions<CalculadoraOptions>` y las vistas compartidas usan `@inject`. |
| Página que muestra elementos del WebAPI | `Apartamentos` (con filtros), `Residenciales`, `Detalle` y las cifras de la portada. |
| Página que modifica elementos de un modelo | `Apartamentos/Editar/{id}` modifica un apartamento con PUT. `Crear` registra con POST y el botón **Eliminar** del detalle borra con DELETE. |

## Cómo demostrarlo en clase

1. Inicia la API y el sitio. En Inicio aparecen 2 residenciales, 6 apartamentos, 5 disponibles y precios desde RD$3.2 M. En la terminal del sitio, o con `docker compose logs -f razor`, aparecen mensajes como `Sending HTTP request GET http://localhost:5143/api/apartamentos`: cada página consulta la API desde el servidor.
2. En la búsqueda rápida elige **Torres del Cibao** y **2+**. La URL queda como `/Apartamentos?ResidencialId=2&Habitaciones=2` y aparecen PH-10 y 5C. En `Apartamentos/Index.cshtml.cs` se ve que esos valores llenan las propiedades `[BindProperty(SupportsGet = true)]`.
3. En Residenciales busca «santiago» o «PISCINA». La búsqueda no distingue mayúsculas ni tildes.
4. En Apartamentos cambia los filtros. Se aplican solos porque `site.js` envía el formulario al cambiar un campo. Prueba **Limpiar filtros**.
5. Pulsa **Nuevo apartamento**. Escribe solo espacios en el número, deja el residencial sin elegir y pulsa **Registrar**. Aparecen los mensajes de validación de `ModelState` y los demás campos conservan sus valores. Mientras escribes, la vista previa enciende una ventana por habitación (`formulario.js`). Completa el formulario y registra: el sitio abre el detalle con un aviso guardado en `TempData`.
6. Pulsa **Editar**, cambia el precio y desactiva **Disponible para la venta**. Guarda y comprueba el cambio en Swagger con `GET /api/Apartamentos/{id}`.
7. Pulsa **Calcular cuota mensual**. La calculadora carga el precio del apartamento. Mueve el inicial y el plazo: la cuota, la barra y la tabla cambian sin recargar la página. Los valores iniciales (12.5 %, 20 años y 20 % de inicial) vienen de la sección `Calculadora` de `appsettings.json`. Cambia uno, reinicia el sitio y pulsa **Restablecer valores**.
8. Pulsa **Eliminar**. La función `confirmarEliminacion` pide confirmación antes de enviar el formulario al handler `OnPostEliminarAsync`.
9. Detén la API (`Ctrl+C` en su terminal o `docker compose stop api`) y recarga cualquier página. En lugar de un error aparece el aviso **No se pudo consultar el catálogo** con un botón para reintentar. La calculadora sigue funcionando con un precio escrito a mano. Vuelve a iniciar la API y pulsa **Reintentar**.
10. Abre `/Apartamentos/Detalle/999` para ver la página 404 personalizada. Cambia el tema con el botón de luna o sol.

## Flujo de una solicitud

```
Navegador ── GET /Apartamentos?Habitaciones=2 ──▶ Apartamentos/Index.cshtml.cs
                                                   │ [BindProperty(SupportsGet = true)] Habitaciones = 2
                                                   │ OnGetAsync llama a ICatalogoApiService (inyectado)
                                                   ▼
                               CatalogoApiService ── HttpClient ──▶ GET http://localhost:5143/api/apartamentos
                               (BaseUrl de appsettings.json)        ApartamentosController responde JSON
                                                   │
                                                   ▼ List<Apartamento> → filtra y ordena → propiedad Resultados
Navegador ◀── HTML ── Apartamentos/Index.cshtml recorre @Model.Resultados con @foreach y dibuja _TarjetaApartamento
```

Al guardar un formulario el camino es el inverso. `[BindProperty]` arma el objeto `Apartamento` con los campos enviados y `ModelState` revisa los atributos de validación. Después el servicio lo envía como JSON con `PostAsJsonAsync` o `PutAsJsonAsync`. Si la API lo rechaza, su mensaje se agrega a `ModelState` y aparece en el resumen de validación. Si lo acepta, la página redirige al detalle y deja el aviso en `TempData`.

## Ejecutar la API con SQL Server

La API también incluye servicios que consultan SQL Server. En una instalación nueva ejecuta primero `CatalogoApartamentosAPI/Database/CrearBaseDatos.sql` y luego `CatalogoApartamentosAPI/Database/DatosIniciales.sql` desde SSMS.

La conexión se configura en `CatalogoApartamentosAPI/appsettings.json`. El valor incluido usa LocalDB con autenticación de Windows. Si tu base está en otra instancia, ajusta `ConnectionStrings:DefaultConnection` o usa la variable de entorno `ConnectionStrings__DefaultConnection`. Detén la API de demostración antes de arrancar este perfil.

```powershell
dotnet run --project .\CatalogoApartamentosAPI --launch-profile "SQL Server"
```

El sitio usa las mismas rutas en ambos perfiles. Con SQL Server los cambios hechos desde Editar, Crear y Eliminar quedan guardados en la base de datos.
