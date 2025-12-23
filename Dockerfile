# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY RadisDB.sln .
COPY src/RadisDB.Core/RadisDB.Core.csproj src/RadisDB.Core/
COPY src/RadisDB.Infrastructure/RadisDB.Infrastructure.csproj src/RadisDB.Infrastructure/
COPY src/RadisDB.Protocol/RadisDB.Protocol.csproj src/RadisDB.Protocol/
COPY src/RadisDB.Security/RadisDB.Security.csproj src/RadisDB.Security/
COPY src/RadisDB.Server/RadisDB.Server.csproj src/RadisDB.Server/

# Restore dependencies
RUN dotnet restore

# Copy everything else and build
COPY . .
WORKDIR /src/src/RadisDB.Server
RUN dotnet publish -c Release -o /app --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine
WORKDIR /app

# Install curl for health checks
RUN apk add --no-cache curl

# Copy from build stage
COPY --from=build /app .

# Create data directory
RUN mkdir -p /data && chmod 777 /data

# Expose ports
EXPOSE 6379 8080

# Volume for persistence
VOLUME /data

# Environment variables (defaults)
ENV RADIS_PORT=6379 \
    RADIS_HTTP_PORT=8080 \
    RADIS_MAX_MEMORY_MB=256 \
    RADIS_DATABASE_COUNT=16 \
    RADIS_LOG_LEVEL=Information \
    RADIS_METRICS_ENABLED=true \
    RADIS_SNAPSHOT_INTERVAL_SEC=300 \
    RADIS_PERSISTENCE_ENABLED=true \
    RADIS_PERSISTENCE_PATH=/data \
    RADIS_MAX_CONNECTIONS=10000

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

# Run application
ENTRYPOINT ["dotnet", "RadisDB.Server.dll"]
