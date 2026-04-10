# ── Build stage ─────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY WeatherApi/WeatherApi.csproj WeatherApi/
RUN dotnet restore WeatherApi/WeatherApi.csproj

COPY WeatherApi/ WeatherApi/
RUN dotnet publish WeatherApi/WeatherApi.csproj -c Release -o /app/publish --no-restore

# ── Runtime stage ────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WeatherApi.dll"]
