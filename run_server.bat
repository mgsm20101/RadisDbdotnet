@echo off
cd /d "%~dp0"
set RADIS_PORT=6379
set RADIS_HTTP_PORT=8080
set RADIS_PASSWORD=testpass
dotnet run --project src/RadisDB.Server/RadisDB.Server.csproj --no-build
