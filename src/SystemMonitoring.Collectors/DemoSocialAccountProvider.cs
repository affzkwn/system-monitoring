using SystemMonitoring.Core;
using SystemMonitoring.Core.Metrics;

namespace SystemMonitoring.Collectors;

public sealed class DemoSocialAccountProvider(IConfiguration configuration) : ISocialAccountProvider
{
    public Task<AccountSnapshot> GetAccountSnapshotAsync(CancellationToken cancellationToken)
    {
        var snapshot = new AccountSnapshot(
            configuration["SocialMonitoring:Provider"] ?? "threads",
            configuration["SocialMonitoring:AccountId"] ?? "demo-account",
            1250,
            380,
            42,
            DateTime.UtcNow);

        return Task.FromResult(snapshot);
    }
}
