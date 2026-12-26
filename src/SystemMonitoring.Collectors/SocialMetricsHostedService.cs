using Prometheus;
using SystemMonitoring.Core;

namespace SystemMonitoring.Collectors;

public sealed class SocialMetricsHostedService(
    ISocialAccountProvider provider,
    IConfiguration configuration,
    ILogger<SocialMetricsHostedService> logger) : BackgroundService
{
    private static readonly Gauge Followers = Metrics.CreateGauge(
        "social_account_followers", "Current social account followers.",
        ["provider", "account_id"]);

    private static readonly Gauge Following = Metrics.CreateGauge(
        "social_account_following", "Current social accounts followed.",
        ["provider", "account_id"]);

    private static readonly Gauge Posts = Metrics.CreateGauge(
        "social_account_posts", "Current published social posts.",
        ["provider", "account_id"]);

    private static readonly Gauge LastFetch = Metrics.CreateGauge(
        "social_account_last_fetch_timestamp_seconds", "Last successful social account fetch.",
        ["provider", "account_id"]);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalSeconds = configuration.GetValue("SocialMonitoring:PollIntervalSeconds", 300);
        if (intervalSeconds < 15)
        {
            throw new InvalidOperationException("SocialMonitoring:PollIntervalSeconds must be at least 15.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var snapshot = await provider.GetAccountSnapshotAsync(stoppingToken);
                Followers.WithLabels(snapshot.Provider, snapshot.AccountId).Set(snapshot.Followers);
                Following.WithLabels(snapshot.Provider, snapshot.AccountId).Set(snapshot.Following);
                Posts.WithLabels(snapshot.Provider, snapshot.AccountId).Set(snapshot.Posts);
                LastFetch.WithLabels(snapshot.Provider, snapshot.AccountId)
                    .Set(new DateTimeOffset(snapshot.FetchedAtUtc).ToUnixTimeSeconds());
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to collect social account metrics.");
            }

            await Task.Delay(TimeSpan.FromSeconds(intervalSeconds), stoppingToken);
        }
    }
}
