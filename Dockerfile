# Dockerfile

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copia el archivo .csproj primero para aprovechar el caché de Nuget
# Reemplaza 'TalentoPlus.csproj' con el nombre real de tu archivo de proyecto
COPY TalentoPlus.csproj . 

# Copia el archivo .sln (si existe)
# COPY TalentoPlus.sln . 

# Restaura dependencias (usa el archivo .csproj)
RUN dotnet restore 

# Copia el resto de los archivos del proyecto
COPY . .

# Publica la aplicación
# Reemplaza 'TalentoPlus.csproj' con el nombre real de tu archivo de proyecto
RUN dotnet publish TalentoPlus.csproj -c Release -o /app/publish 

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
# Reemplaza 'TalentoPlus.dll' con el nombre real de tu DLL
ENTRYPOINT ["dotnet", "TalentoPlus.dll"]