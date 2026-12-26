FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/SystemMonitoring.Core/SystemMonitoring.Core.csproj src/SystemMonitoring.Core/
COPY src/SystemMonitoring.Collectors/SystemMonitoring.Collectors.csproj src/SystemMonitoring.Collectors/
RUN dotnet restore src/SystemMonitoring.Collectors/SystemMonitoring.Collectors.csproj
COPY src/SystemMonitoring.Core/ src/SystemMonitoring.Core/
COPY src/SystemMonitoring.Collectors/ src/SystemMonitoring.Collectors/
RUN dotnet publish src/SystemMonitoring.Collectors/SystemMonitoring.Collectors.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "SystemMonitoring.Collectors.dll"]
