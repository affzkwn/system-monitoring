# .NET Social Monitoring Architecture Plan

## Goal

Collect publicly available account metrics for a configured social account and expose them for Prometheus/Grafana. The initial provider is Threads. API credentials and the selected Threads account are prerequisites for live collection.

## Proposed services

- **SystemMonitoring.Core**: provider-neutral models, interfaces, metric mapping, and validation.
- **SystemMonitoring.Collectors**: ASP.NET Core hosted collector and provider adapters.
- **Threads adapter**: official Threads API/OAuth integration, isolated behind `ISocialAccountProvider`.
- **Prometheus**: scrapes the collector's `/metrics` endpoint.
- **Grafana**: dashboards and alerts based on scraped metrics.

## Runtime flow

1. Load provider, account, polling interval, and secret references from configuration.
2. Authenticate through the provider adapter.
3. Poll account metadata.
4. Normalize provider response into `AccountSnapshot`.
5. Update in-memory metrics; expose them through the ASP.NET Core Prometheus endpoint.
6. Prometheus scrapes the endpoint and stores samples.
7. Grafana queries Prometheus for dashboards and alerts.

## Initial metrics

- `social_account_followers`
- `social_account_following`
- `social_account_posts`
- `social_account_last_fetch_timestamp_seconds`

Each metric includes `provider` and `account_id` labels. Labels and source values must be escaped/validated; provider/account identifiers must not be treated as arbitrary PromQL input.

## Security and operations

- Store OAuth/API secrets in environment variables or a secret manager, never source control.
- Use least-privilege scopes and short-lived tokens when supported.
- Rotate credentials and support provider/API error handling.
- Add redaction to logs and avoid logging tokens or full account payloads.
- Apply polling backoff and a circuit breaker to handle provider rate limits.
- Expose health/readiness endpoints and application/collector metrics.
- Run Prometheus and Grafana with restricted network exposure; Grafana uses a persistent data volume.

## Repository layout

```text
src/
  SystemMonitoring.Core/
  SystemMonitoring.Collectors/
tests/
  SystemMonitoring.Tests/
deploy/
  docker-compose.yml
  prometheus/
  grafana/
```

## TDD starting point

The initial unit test defines expected provider-neutral-to-Prometheus text behavior. Production code will be added only after confirming that test fails without the core implementation.

## Prerequisites for live Threads collection

- Official Threads developer/API access and a configured app.
- OAuth or supported credential flow.
- Account authorization.
- Confirmed API fields and permissions for followers, following, posts, and account metadata.
- Provider terms/privacy review and retention policy.

## Next implementation slices

1. Add core models and Prometheus text formatter; make the initial test pass.
2. Add ASP.NET Core metrics endpoint and hosted collector skeleton.
3. Add a provider interface and a Threads adapter once API access/details are available.
4. Add Docker Compose for collector, Prometheus, and Grafana.
5. Add Grafana provisioning, dashboards, health checks, and alert rules.

## Dashboard scope

The provisioned **Social Account Activity** dashboard covers:

- Provider/account filtering.
- Current followers, following, posts, and collection freshness.
- Follower and account activity trends.
- 24-hour follower and post changes.
- Prometheus scrape/collector availability.

Out of scope until provider APIs expose supported fields:

- Per-post impressions, reach, engagement, replies, shares, and likes.
- Cross-account/provider comparison beyond labels and filters.
- OAuth/API credential operations and live Threads account ingestion.
- Alert delivery and on-call routing (Grafana alert rules should be added after live collection is reliable).
