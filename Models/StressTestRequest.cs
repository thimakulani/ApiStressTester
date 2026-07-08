namespace ApiStressTester.Models;

public sealed class StressTestRequest
{
    public required string Url { get; init; }

    public required string Method { get; init; }

    public Dictionary<string, string> Headers { get; init; } = [];

    public string? Body { get; init; }

    public int TotalRequests { get; init; }

    public int ConcurrentUsers { get; init; }

    public int DelayMilliseconds { get; init; }

    public int TimeoutSeconds { get; init; }
}
