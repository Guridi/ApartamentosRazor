# Compila el sitio Razor Pages con el SDK de .NET 10.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY CatalogoApartamentosRazor.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish -c Release -o /app --no-restore

# Ejecuta el sitio con el runtime de ASP.NET Core.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_URLS=http://+:5180
EXPOSE 5180
ENTRYPOINT ["dotnet", "CatalogoApartamentosRazor.dll"]
