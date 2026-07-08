namespace ApiStressTester.Models;

public sealed class StressTestResult
{
    public int RequestNumber { get; init; }

    public required string Method { get; init; }

    public required string Url { get; init; }

    public int? StatusCode { get; init; }

    public bool IsSuccess { get; init; }

    public long ResponseTimeMs { get; init; }

    public string? ErrorMessage { get; init; }

    public DateTime Timestamp { get; init; }
}
