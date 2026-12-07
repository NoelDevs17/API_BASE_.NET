# Imagen base del SDK para compilar
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar los archivos del proyecto
COPY ["../SSG.backend.Application/SSG.backend.Application.csproj", "SSG.backend.Application/"]
COPY ["../SSG.backend.Domain/SSG.backend.Domain.csproj", "SSG.backend.Domain/"]
COPY ["../SSG.backend.Infrastructure/SSG.backend.Infrastructure.csproj", "SSG.backend.Infrastructure/"]
COPY ["../SSG.backend.API/SSG.backend.API.csproj", "SSG.backend.API/"]


# Copiar todo el código
COPY . .

# Publicar la app
WORKDIR "/src/SSG.backend.API"
RUN dotnet publish -c Release -o /app/publish

# Imagen base para ejecutar la app
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

# Puerto expuesto por la API (ej. 5000)
EXPOSE 5000
ENTRYPOINT ["dotnet", "SSG.backend.API.dll"]
