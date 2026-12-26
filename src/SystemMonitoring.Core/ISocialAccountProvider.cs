using SystemMonitoring.Core.Metrics;

namespace SystemMonitoring.Core;

public interface ISocialAccountProvider
{
    Task<AccountSnapshot> GetAccountSnapshotAsync(CancellationToken cancellationToken);
}
