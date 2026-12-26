# system-monitoring

Monitor social account metrics with a .NET Core collector, Prometheus, and Grafana.

## Run locally

Requires the .NET 10 SDK. The collector currently uses a deterministic demo provider; live Threads collection requires official API access and credentials.

```powershell
dotnet run --project src/SystemMonitoring.Collectors/SystemMonitoring.Collectors.csproj
```

Endpoints:

- `http://localhost:5132/health`
- `http://localhost:5132/metrics`

## Run the observability stack

```powershell
docker compose up --build
```

Services:

- Collector: `http://localhost:8080`
- Prometheus: `http://localhost:9090`
- Grafana: `http://localhost:3000` (initial credentials: `admin` / `admin`)

Grafana is provisioned with the Prometheus datasource and Social Account Monitoring dashboard.

## Tests

```powershell
dotnet test SystemMonitoring.slnx
```
