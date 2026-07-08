# API Stress Tester

A Windows Forms desktop application for controlled API stress testing and performance analysis.

## Requirements

- Windows
- .NET 10 SDK or later

## Run

```powershell
dotnet restore
dotnet run
```

The project targets `net10.0-windows` and uses Windows Forms.

To edit the UI with drag and drop, open the project in Visual Studio, then open `MainForm.cs` with the Windows Forms Designer.

## Project Structure

- `Program.cs` - Application entry point.
- `MainForm.cs` - Windows Forms behavior, validation, live results, chart, and export actions.
- `MainForm.Designer.cs` - Designer-friendly WinForms layout for Visual Studio drag-and-drop editing.
- `Models/StressTestRequest.cs` - Test configuration.
- `Models/StressTestResult.cs` - Individual request result.
- `Models/StressTestSummary.cs` - Final summary metrics.
- `Models/StressTestProgress.cs` - Live progress snapshot.
- `Models/StressTestRunResult.cs` - Completed run results and summary.
- `Services/StressTestService.cs` - Async HTTP stress test engine.

## Local Test Examples

GET:

```text
https://localhost:5001/api/health
```

POST:

```text
https://localhost:5001/api/test
```

Body:

```json
{
  "name": "Stress Test",
  "message": "Testing API performance"
}
```

## Safe Testing Notes

- Test only APIs you own or have explicit permission to test.
- Start with a local API and low values, such as 20 requests and 2 concurrent users.
- Increase request count and concurrency gradually while watching CPU, memory, logs, and database load.
- Avoid testing shared, production, or third-party systems unless you have written authorization and a defined test window.
- Use the delay setting to keep tests controlled and representative of expected traffic.
