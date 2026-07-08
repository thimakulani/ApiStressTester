namespace ApiStressTester.Models;

public sealed class StressTestSummary
{
    public int TotalRequests { get; init; }

    public int SuccessCount { get; init; }

    public int FailureCount { get; init; }

    public double AverageResponseTimeMs { get; init; }

    public long MinResponseTimeMs { get; init; }

    public long MaxResponseTimeMs { get; init; }

    public double RequestsPerSecond { get; init; }

    public Dictionary<int, int> StatusCodeBreakdown { get; init; } = [];

    public int ErrorCount { get; init; }

    public TimeSpan TotalDuration { get; init; }

    public int? MostCommonStatusCode { get; init; }
}
