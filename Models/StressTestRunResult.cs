namespace ApiStressTester.Models;

public sealed class StressTestRunResult
{
    public IReadOnlyList<StressTestResult> Results { get; init; } = [];

    public required StressTestSummary Summary { get; init; }

    public bool WasCanceled { get; init; }
}
