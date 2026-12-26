namespace SystemMonitoring.Core.Metrics;

public sealed record AccountSnapshot(
    string Provider,
    string AccountId,
    long Followers,
    long Following,
    long Posts,
    DateTime FetchedAtUtc);
