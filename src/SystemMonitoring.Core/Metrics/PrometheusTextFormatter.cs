using System.Globalization;
using System.Text;

namespace SystemMonitoring.Core.Metrics;

public static class PrometheusTextFormatter
{
    public static string FormatAccountSnapshot(AccountSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var labels = $"provider=\"{EscapeLabel(snapshot.Provider)}\",account_id=\"{EscapeLabel(snapshot.AccountId)}\"";
        var timestamp = snapshot.FetchedAtUtc.ToUniversalTime()
            .Subtract(DateTime.UnixEpoch)
            .Ticks / TimeSpan.TicksPerSecond;

        var result = new StringBuilder();
        result.AppendLine($"social_account_followers{{{labels}}} {snapshot.Followers.ToString(CultureInfo.InvariantCulture)}");
        result.AppendLine($"social_account_following{{{labels}}} {snapshot.Following.ToString(CultureInfo.InvariantCulture)}");
        result.AppendLine($"social_account_posts{{{labels}}} {snapshot.Posts.ToString(CultureInfo.InvariantCulture)}");
        result.Append($"social_account_last_fetch_timestamp_seconds{{{labels}}} {timestamp.ToString(CultureInfo.InvariantCulture)}");
        return result.ToString();
    }

    private static string EscapeLabel(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal)
            .Replace("\"", "\\\"", StringComparison.Ordinal);
}
