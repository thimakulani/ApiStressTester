using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using ApiStressTester.Models;

namespace ApiStressTester.Services;

public sealed class StressTestService : IDisposable
{
    private readonly HttpClient _httpClient = new();

    public async Task<StressTestRunResult> RunAsync(
        StressTestRequest request,
        IProgress<StressTestProgress>? progress,
        CancellationToken cancellationToken)
    {
        _httpClient.Timeout = TimeSpan.FromSeconds(request.TimeoutSeconds);

        using var semaphore = new SemaphoreSlim(request.ConcurrentUsers, request.ConcurrentUsers);
        var results = new ConcurrentBag<StressTestResult>();
        var statusCodes = new Dictionary<int, int>();
        var metricsLock = new object();
        var runStopwatch = Stopwatch.StartNew();
        var completed = 0;
        var success = 0;
        var failure = 0;
        var errors = 0;
        var responseTimeSum = 0L;
        var minResponseTime = long.MaxValue;
        var maxResponseTime = 0L;

        var tasks = Enumerable.Range(1, request.TotalRequests)
            .Select(requestNumber => RunSingleWithConcurrencyAsync(request, requestNumber))
            .ToArray();

        var taskResults = await Task.WhenAll(tasks).ConfigureAwait(false);
        runStopwatch.Stop();

        foreach (var result in taskResults.Where(result => result is not null))
        {
            results.Add(result!);
        }

        var orderedResults = results
            .OrderBy(result => result.RequestNumber)
            .ToList();

        return new StressTestRunResult
        {
            Results = orderedResults,
            Summary = BuildSummary(orderedResults, runStopwatch.Elapsed),
            WasCanceled = cancellationToken.IsCancellationRequested
        };

        async Task<StressTestResult?> RunSingleWithConcurrencyAsync(StressTestRequest testRequest, int requestNumber)
        {
            var acquired = false;

            try
            {
                await semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
                acquired = true;

                if (cancellationToken.IsCancellationRequested)
                {
                    return null;
                }

                var result = await ExecuteSingleRequestAsync(testRequest, requestNumber, cancellationToken)
                    .ConfigureAwait(false);

                if (testRequest.DelayMilliseconds > 0 && !cancellationToken.IsCancellationRequested)
                {
                    await Task.Delay(testRequest.DelayMilliseconds, cancellationToken).ConfigureAwait(false);
                }

                PublishProgress(result);
                return result;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return null;
            }
            finally
            {
                if (acquired)
                {
                    semaphore.Release();
                }
            }
        }

        void PublishProgress(StressTestResult result)
        {
            StressTestProgress snapshot;

            lock (metricsLock)
            {
                completed++;

                if (result.IsSuccess)
                {
                    success++;
                }
                else
                {
                    failure++;
                }

                if (!string.IsNullOrWhiteSpace(result.ErrorMessage))
                {
                    errors++;
                }

                responseTimeSum += result.ResponseTimeMs;
                minResponseTime = Math.Min(minResponseTime, result.ResponseTimeMs);
                maxResponseTime = Math.Max(maxResponseTime, result.ResponseTimeMs);

                if (result.StatusCode.HasValue)
                {
                    statusCodes[result.StatusCode.Value] = statusCodes.GetValueOrDefault(result.StatusCode.Value) + 1;
                }

                snapshot = new StressTestProgress
                {
                    Result = result,
                    CompletedRequests = completed,
                    SuccessCount = success,
                    FailureCount = failure,
                    AverageResponseTimeMs = completed == 0 ? 0 : responseTimeSum / (double)completed,
                    MinResponseTimeMs = completed == 0 || minResponseTime == long.MaxValue ? 0 : minResponseTime,
                    MaxResponseTimeMs = maxResponseTime,
                    RequestsPerSecond = runStopwatch.Elapsed.TotalSeconds <= 0
                        ? 0
                        : completed / runStopwatch.Elapsed.TotalSeconds,
                    StatusCodeBreakdown = new Dictionary<int, int>(statusCodes),
                    ErrorCount = errors,
                    PercentComplete = completed * 100d / request.TotalRequests
                };
            }

            progress?.Report(snapshot);
        }
    }

    private async Task<StressTestResult> ExecuteSingleRequestAsync(
        StressTestRequest request,
        int requestNumber,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        var timestamp = DateTime.Now;

        try
        {
            using var message = BuildRequestMessage(request);
            using var response = await _httpClient
                .SendAsync(message, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);

            stopwatch.Stop();

            return new StressTestResult
            {
                RequestNumber = requestNumber,
                Method = request.Method,
                Url = request.Url,
                StatusCode = (int)response.StatusCode,
                IsSuccess = response.IsSuccessStatusCode,
                ResponseTimeMs = stopwatch.ElapsedMilliseconds,
                ErrorMessage = response.IsSuccessStatusCode ? null : response.ReasonPhrase,
                Timestamp = timestamp
            };
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            stopwatch.Stop();

            return BuildFailedResult(
                request,
                requestNumber,
                stopwatch.ElapsedMilliseconds,
                "Request timed out.",
                timestamp);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            stopwatch.Stop();

            return BuildFailedResult(
                request,
                requestNumber,
                stopwatch.ElapsedMilliseconds,
                ex.Message,
                timestamp);
        }
    }

    private static HttpRequestMessage BuildRequestMessage(StressTestRequest request)
    {
        var message = new HttpRequestMessage(new HttpMethod(request.Method), request.Url);

        if (RequiresBody(request.Method) && !string.IsNullOrWhiteSpace(request.Body))
        {
            message.Content = new StringContent(request.Body, Encoding.UTF8, "application/json");
        }

        foreach (var (key, value) in request.Headers)
        {
            if (key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
            {
                ApplyContentType(message, value);
                continue;
            }

            if (!message.Headers.TryAddWithoutValidation(key, value) && message.Content is not null)
            {
                message.Content.Headers.TryAddWithoutValidation(key, value);
            }
        }

        return message;
    }

    private static void ApplyContentType(HttpRequestMessage message, string value)
    {
        if (message.Content is null)
        {
            return;
        }

        if (MediaTypeHeaderValue.TryParse(value, out var mediaType))
        {
            message.Content.Headers.ContentType = mediaType;
        }
    }

    private static bool RequiresBody(string method) =>
        method.Equals("POST", StringComparison.OrdinalIgnoreCase)
        || method.Equals("PUT", StringComparison.OrdinalIgnoreCase)
        || method.Equals("PATCH", StringComparison.OrdinalIgnoreCase);

    private static StressTestResult BuildFailedResult(
        StressTestRequest request,
        int requestNumber,
        long elapsedMilliseconds,
        string errorMessage,
        DateTime timestamp) =>
        new()
        {
            RequestNumber = requestNumber,
            Method = request.Method,
            Url = request.Url,
            StatusCode = null,
            IsSuccess = false,
            ResponseTimeMs = elapsedMilliseconds,
            ErrorMessage = errorMessage,
            Timestamp = timestamp
        };

    private static StressTestSummary BuildSummary(IReadOnlyCollection<StressTestResult> results, TimeSpan duration)
    {
        var completed = results.Count;
        var successes = results.Count(result => result.IsSuccess);
        var failures = completed - successes;
        var statusCodes = results
            .Where(result => result.StatusCode.HasValue)
            .GroupBy(result => result.StatusCode!.Value)
            .OrderBy(group => group.Key)
            .ToDictionary(group => group.Key, group => group.Count());

        return new StressTestSummary
        {
            TotalRequests = completed,
            SuccessCount = successes,
            FailureCount = failures,
            AverageResponseTimeMs = completed == 0 ? 0 : results.Average(result => result.ResponseTimeMs),
            MinResponseTimeMs = completed == 0 ? 0 : results.Min(result => result.ResponseTimeMs),
            MaxResponseTimeMs = completed == 0 ? 0 : results.Max(result => result.ResponseTimeMs),
            RequestsPerSecond = duration.TotalSeconds <= 0 ? 0 : completed / duration.TotalSeconds,
            StatusCodeBreakdown = statusCodes,
            ErrorCount = results.Count(result => !string.IsNullOrWhiteSpace(result.ErrorMessage)),
            TotalDuration = duration,
            MostCommonStatusCode = statusCodes
                .OrderByDescending(pair => pair.Value)
                .ThenBy(pair => pair.Key)
                .Select(pair => (int?)pair.Key)
                .FirstOrDefault()
        };
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
