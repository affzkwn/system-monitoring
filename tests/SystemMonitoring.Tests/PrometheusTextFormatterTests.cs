using SystemMonitoring.Core.Metrics;

namespace SystemMonitoring.Tests;

public class PrometheusTextFormatterTests
{
    [Fact]
    public void FormatAccountSnapshot_WritesPrometheusLabelsAndValues()
    {
        var snapshot = new AccountSnapshot(
            Provider: "threads",
            AccountId: "account-123",
            Followers: 1250,
            Following: 380,
            Posts: 42,
            FetchedAtUtc: new DateTime(2026, 12, 26, 7, 0, 0, DateTimeKind.Utc));

        var result = PrometheusTextFormatter.FormatAccountSnapshot(snapshot);

        Assert.Contains(
            "social_account_followers{provider=\"threads\",account_id=\"account-123\"} 1250",
            result);
        Assert.Contains(
            "social_account_following{provider=\"threads\",account_id=\"account-123\"} 380",
            result);
        Assert.Contains(
            "social_account_posts{provider=\"threads\",account_id=\"account-123\"} 42",
            result);
        Assert.Contains(
            "social_account_last_fetch_timestamp_seconds{provider=\"threads\",account_id=\"account-123\"} 1798268400",
            result);
    }
}
