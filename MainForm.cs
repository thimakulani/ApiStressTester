using System.Globalization;
using System.Text;
using System.Text.Json;
using ApiStressTester.Models;
using ApiStressTester.Services;

namespace ApiStressTester;

public partial class MainForm : Form
{
    private readonly StressTestService _stressTestService = new();
    private readonly List<StressTestResult> _results = [];
    private readonly List<long> _responseTimes = [];

    private CancellationTokenSource? _cancellationTokenSource;
    private StressTestSummary? _lastSummary;

    public MainForm()
    {
        InitializeComponent();
        UpdateBodyRequirementState();
        UpdateButtonState(isRunning: false);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        if (DesignMode)
        {
            return;
        }

        MessageBox.Show(
            "Use API Stress Tester only with APIs you own or have explicit permission to test. Start with a local API and controlled request counts.",
            "Responsible testing required",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cancellationTokenSource?.Dispose();
            _stressTestService.Dispose();
        }

        base.Dispose(disposing);
    }

    private async void StartButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildRequest(out var request))
        {
            return;
        }

        if (request.TotalRequests >= 10_000 || request.ConcurrentUsers >= 500)
        {
            var confirmation = MessageBox.Show(
                "This is a large test. Confirm that you own or have explicit permission to test this API and that the target can safely handle this load.",
                "Confirm large test",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }
        }

        ClearResults();
        UpdateButtonState(isRunning: true);
        _cancellationTokenSource = new CancellationTokenSource();

        try
        {
            var progress = new Progress<StressTestProgress>(UpdateLiveResults);
            var runResult = await _stressTestService.RunAsync(request, progress, _cancellationTokenSource.Token);

            foreach (var result in runResult.Results.Where(result => !_results.Any(existing => existing.RequestNumber == result.RequestNumber)))
            {
                AddResultRow(result);
            }

            _lastSummary = runResult.Summary;
            _summaryTextBox.Text = FormatSummary(runResult.Summary, runResult.WasCanceled);
            UpdateButtonState(isRunning: false);

            MessageBox.Show(
                runResult.WasCanceled ? "Test stopped safely." : "Test completed.",
                "API Stress Tester",
                MessageBoxButtons.OK,
                runResult.WasCanceled ? MessageBoxIcon.Information : MessageBoxIcon.None);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"The test could not be completed.\r\n\r\n{ex.Message}",
                "Test error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
            UpdateButtonState(isRunning: false);
        }
    }

    private void StopButton_Click(object? sender, EventArgs e)
    {
        _cancellationTokenSource?.Cancel();
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        ClearResults();
    }

    private void ExportCsvButton_Click(object? sender, EventArgs e)
    {
        ExportResultsToCsv();
    }

    private void ExportSummaryButton_Click(object? sender, EventArgs e)
    {
        ExportSummaryToTxt();
    }

    private void MethodComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateBodyRequirementState();
    }

    private bool TryBuildRequest(out StressTestRequest request)
    {
        request = null!;

        if (!Uri.TryCreate(_urlTextBox.Text.Trim(), UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            ShowValidationError("Enter a valid HTTP or HTTPS API URL.");
            return false;
        }

        var totalRequests = (int)_totalRequestsInput.Value;
        var concurrentUsers = (int)_concurrentUsersInput.Value;
        var timeoutSeconds = (int)_timeoutInput.Value;

        if (totalRequests <= 0)
        {
            ShowValidationError("Number of requests must be greater than 0.");
            return false;
        }

        if (concurrentUsers <= 0)
        {
            ShowValidationError("Concurrent users must be greater than 0.");
            return false;
        }

        if (concurrentUsers > totalRequests)
        {
            ShowValidationError("Concurrent users cannot be greater than the number of requests.");
            return false;
        }

        if (timeoutSeconds <= 0)
        {
            ShowValidationError("Timeout must be greater than 0.");
            return false;
        }

        if (!TryParseHeaders(_headersTextBox.Text, out var headers, out var headerError))
        {
            ShowValidationError(headerError);
            return false;
        }

        var method = _methodComboBox.SelectedItem?.ToString() ?? "GET";
        var body = _bodyTextBox.Text.Trim();

        if (RequiresBody(method))
        {
            if (string.IsNullOrWhiteSpace(body))
            {
                ShowValidationError("Request body is required for POST, PUT, and PATCH.");
                return false;
            }

            if (!IsValidJson(body, out var jsonError))
            {
                ShowValidationError($"Request body must be valid JSON.\r\n\r\n{jsonError}");
                return false;
            }
        }

        request = new StressTestRequest
        {
            Url = uri.ToString(),
            Method = method,
            Headers = headers,
            Body = RequiresBody(method) ? body : null,
            TotalRequests = totalRequests,
            ConcurrentUsers = concurrentUsers,
            DelayMilliseconds = (int)_delayInput.Value,
            TimeoutSeconds = timeoutSeconds
        };

        return true;
    }

    private static bool TryParseHeaders(string input, out Dictionary<string, string> headers, out string error)
    {
        headers = [];
        error = string.Empty;

        var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            var separatorIndex = line.IndexOf(':');
            if (separatorIndex <= 0 || separatorIndex == line.Length - 1)
            {
                error = $"Invalid header line: \"{line}\". Use Name: Value.";
                return false;
            }

            var name = line[..separatorIndex].Trim();
            var value = line[(separatorIndex + 1)..].Trim();

            if (name.Any(char.IsWhiteSpace))
            {
                error = $"Invalid header name: \"{name}\".";
                return false;
            }

            headers[name] = value;
        }

        return true;
    }

    private static bool IsValidJson(string input, out string error)
    {
        error = string.Empty;

        try
        {
            using var document = JsonDocument.Parse(input);
            return true;
        }
        catch (JsonException ex)
        {
            error = ex.Message;
            return false;
        }
    }

    private static bool RequiresBody(string method) =>
        method.Equals("POST", StringComparison.OrdinalIgnoreCase)
        || method.Equals("PUT", StringComparison.OrdinalIgnoreCase)
        || method.Equals("PATCH", StringComparison.OrdinalIgnoreCase);

    private static void ShowValidationError(string message)
    {
        MessageBox.Show(message, "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void UpdateLiveResults(StressTestProgress progress)
    {
        AddResultRow(progress.Result);
        UpdateMetricLabels(
            progress.CompletedRequests,
            progress.SuccessCount,
            progress.FailureCount,
            progress.AverageResponseTimeMs,
            progress.MinResponseTimeMs,
            progress.MaxResponseTimeMs,
            progress.RequestsPerSecond);

        _progressBar.Value = Math.Clamp((int)Math.Round(progress.PercentComplete), 0, 100);
        _progressLabel.Text = $"Progress: {progress.PercentComplete:0.0}%";
        _statusBreakdownTextBox.Text = FormatStatusBreakdown(progress.StatusCodeBreakdown);
    }

    private void AddResultRow(StressTestResult result)
    {
        _results.Add(result);
        _responseTimes.Add(result.ResponseTimeMs);

        _resultsGrid.Rows.Add(
            result.RequestNumber,
            result.Method,
            result.Url,
            result.StatusCode?.ToString(CultureInfo.InvariantCulture) ?? "",
            result.IsSuccess ? "Yes" : "No",
            result.ResponseTimeMs,
            result.ErrorMessage ?? "",
            result.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture));

        if (!string.IsNullOrWhiteSpace(result.ErrorMessage))
        {
            _errorsGrid.Rows.Add(
                result.RequestNumber,
                result.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture),
                result.ErrorMessage);
        }

        _chartPanel.Invalidate();
    }

    private void UpdateMetricLabels(
        int completed,
        int success,
        int failure,
        double averageMs,
        long minMs,
        long maxMs,
        double requestsPerSecond)
    {
        _completedLabel.Text = $"Completed: {completed}";
        _successLabel.Text = $"Successful: {success}";
        _failedLabel.Text = $"Failed: {failure}";
        _averageLabel.Text = $"Average ms: {averageMs:0.00}";
        _minLabel.Text = $"Min ms: {minMs}";
        _maxLabel.Text = $"Max ms: {maxMs}";
        _rpsLabel.Text = $"Requests/sec: {requestsPerSecond:0.00}";
    }

    private static string FormatStatusBreakdown(IReadOnlyDictionary<int, int> statusCodes)
    {
        var builder = new StringBuilder("Status codes\r\n");

        foreach (var pair in statusCodes.OrderBy(pair => pair.Key))
        {
            builder.AppendLine($"{pair.Key}: {pair.Value}");
        }

        return builder.ToString();
    }

    private static string FormatSummary(StressTestSummary summary, bool wasCanceled)
    {
        var builder = new StringBuilder();
        builder.AppendLine(wasCanceled ? "Test stopped by user." : "Test completed.");
        builder.AppendLine();
        builder.AppendLine($"Total duration: {summary.TotalDuration:hh\\:mm\\:ss\\.fff}");
        builder.AppendLine($"Total requests: {summary.TotalRequests}");
        builder.AppendLine($"Successful requests: {summary.SuccessCount}");
        builder.AppendLine($"Failed requests: {summary.FailureCount}");
        builder.AppendLine($"Average response time: {summary.AverageResponseTimeMs:0.00} ms");
        builder.AppendLine($"Minimum response time: {summary.MinResponseTimeMs} ms");
        builder.AppendLine($"Maximum response time: {summary.MaxResponseTimeMs} ms");
        builder.AppendLine($"Requests per second: {summary.RequestsPerSecond:0.00}");
        builder.AppendLine($"Most common status code: {(summary.MostCommonStatusCode?.ToString(CultureInfo.InvariantCulture) ?? "N/A")}");
        builder.AppendLine($"Error count: {summary.ErrorCount}");
        builder.AppendLine();
        builder.AppendLine("Status code breakdown:");

        if (summary.StatusCodeBreakdown.Count == 0)
        {
            builder.AppendLine("N/A");
        }
        else
        {
            foreach (var pair in summary.StatusCodeBreakdown.OrderBy(pair => pair.Key))
            {
                builder.AppendLine($"{pair.Key}: {pair.Value}");
            }
        }

        return builder.ToString();
    }

    private void ClearResults()
    {
        _results.Clear();
        _responseTimes.Clear();
        _lastSummary = null;
        _resultsGrid.Rows.Clear();
        _errorsGrid.Rows.Clear();
        _summaryTextBox.Clear();
        _statusBreakdownTextBox.Text = "Status codes\r\n";
        _progressBar.Value = 0;
        _progressLabel.Text = "Progress: 0%";
        UpdateMetricLabels(0, 0, 0, 0, 0, 0, 0);
        _chartPanel?.Invalidate();
        UpdateButtonState(isRunning: false);
    }

    private void UpdateButtonState(bool isRunning)
    {
        _startButton.Enabled = !isRunning;
        _stopButton.Enabled = isRunning;
        _clearButton.Enabled = !isRunning;
        _exportCsvButton.Enabled = !isRunning && _results.Count > 0;
        _exportSummaryButton.Enabled = !isRunning && _lastSummary is not null;
    }

    private void UpdateBodyRequirementState()
    {
        var method = _methodComboBox.SelectedItem?.ToString() ?? "GET";
        _bodyTextBox.Enabled = RequiresBody(method);
        _bodyTextBox.BackColor = _bodyTextBox.Enabled ? SystemColors.Window : SystemColors.Control;
    }

    private void ExportResultsToCsv()
    {
        if (_results.Count == 0)
        {
            ShowValidationError("There are no results to export.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Export results to CSV",
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            FileName = $"api-stress-results-{DateTime.Now:yyyyMMdd-HHmmss}.csv"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var builder = new StringBuilder();
        builder.AppendLine("RequestNumber,Method,Url,StatusCode,Success,ResponseTimeMs,ErrorMessage,Timestamp");

        foreach (var result in _results.OrderBy(result => result.RequestNumber))
        {
            builder.AppendLine(string.Join(",",
                Csv(result.RequestNumber.ToString(CultureInfo.InvariantCulture)),
                Csv(result.Method),
                Csv(result.Url),
                Csv(result.StatusCode?.ToString(CultureInfo.InvariantCulture) ?? ""),
                Csv(result.IsSuccess.ToString(CultureInfo.InvariantCulture)),
                Csv(result.ResponseTimeMs.ToString(CultureInfo.InvariantCulture)),
                Csv(result.ErrorMessage ?? ""),
                Csv(result.Timestamp.ToString("O", CultureInfo.InvariantCulture))));
        }

        File.WriteAllText(dialog.FileName, builder.ToString(), Encoding.UTF8);
        MessageBox.Show("Results exported successfully.", "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ExportSummaryToTxt()
    {
        if (_lastSummary is null)
        {
            ShowValidationError("There is no summary to export.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Export summary to TXT",
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            FileName = $"api-stress-summary-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        File.WriteAllText(dialog.FileName, _summaryTextBox.Text, Encoding.UTF8);
        MessageBox.Show("Summary exported successfully.", "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static string Csv(string value)
    {
        if (!value.Contains(',') && !value.Contains('"') && !value.Contains('\n') && !value.Contains('\r'))
        {
            return value;
        }

        return $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
    }

    private void ChartPanel_Paint(object? sender, PaintEventArgs e)
    {
        var bounds = _chartPanel.ClientRectangle;
        e.Graphics.Clear(Color.White);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        using var textBrush = new SolidBrush(Color.DimGray);
        e.Graphics.DrawString("Response time by request", Font, textBrush, 8, 8);

        if (_responseTimes.Count < 2)
        {
            e.Graphics.DrawString("Run a test to plot response times.", Font, textBrush, 8, 34);
            return;
        }

        var chartBounds = Rectangle.Inflate(bounds, -42, -28);
        chartBounds.Y += 16;
        chartBounds.Height -= 10;

        using var axisPen = new Pen(Color.Gainsboro);
        e.Graphics.DrawRectangle(axisPen, chartBounds);

        var max = Math.Max(1, _responseTimes.Max());
        var points = _responseTimes
            .Select((time, index) =>
            {
                var x = chartBounds.Left + (index / (float)(_responseTimes.Count - 1)) * chartBounds.Width;
                var y = chartBounds.Bottom - (time / (float)max) * chartBounds.Height;
                return new PointF(x, y);
            })
            .ToArray();

        using var linePen = new Pen(Color.RoyalBlue, 2f);
        e.Graphics.DrawLines(linePen, points);
        e.Graphics.DrawString($"Max {max} ms", Font, textBrush, chartBounds.Left, chartBounds.Top - 16);
    }
}
