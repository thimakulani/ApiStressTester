namespace ApiStressTester.Models;

public sealed class StressTestProgress
{
    public required StressTestResult Result { get; init; }

    public int CompletedRequests { get; init; }

    public int SuccessCount { get; init; }

    public int FailureCount { get; init; }

    public double AverageResponseTimeMs { get; init; }

    public long MinResponseTimeMs { get; init; }

    public long MaxResponseTimeMs { get; init; }

    public double RequestsPerSecond { get; init; }

    public IReadOnlyDictionary<int, int> StatusCodeBreakdown { get; init; } = new Dictionary<int, int>();

    public int ErrorCount { get; init; }

    public double PercentComplete { get; init; }
}
