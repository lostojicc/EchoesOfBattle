# Render-friendly Dockerfile for the modular server layout.
# Build context should be the Server folder.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 10000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/Server.API/Server.API.csproj", "src/Server.API/"]
COPY ["src/Modules/Registry/Server.Registry.API/Server.Registry.API.csproj", "src/Modules/Registry/Server.Registry.API/"]
COPY ["src/Modules/Registry/Server.Registry.Core/Server.Registry.Core.csproj", "src/Modules/Registry/Server.Registry.Core/"]
COPY ["src/Modules/Registry/Server.Registry.Infrastructure/Server.Registry.Infrastructure.csproj", "src/Modules/Registry/Server.Registry.Infrastructure/"]

RUN dotnet restore "./src/Server.API/Server.API.csproj"

COPY . .
WORKDIR "/src/src/Server.API"
RUN dotnet build "./Server.API.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Server.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-10000} dotnet Server.API.dll"]
