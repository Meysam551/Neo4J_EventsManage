using AMP.BlazorUI.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.Text;

namespace AMP.BlazorUI.Pages;

public partial class UploadJson
{
    private string CypherQuery { get; set; } = string.Empty;
    private List<TimeSpan> times = new();
    private string UploadMessage = string.Empty;
    private bool IsLoading = false;

    [Inject]
    private IWebHostEnvironment Env { get; set; } = default!;

    [Inject]
    private IUploadEventService UploadJsonService { get; set; } = default!;

    private async Task HandleFileSelected(InputFileChangeEventArgs e)
    {
        await StartProcessing(e);
    }

    private async Task StartProcessing(InputFileChangeEventArgs e)
    {
        UploadMessage = "";
        IsLoading = true;

        try
        {
            var file = e.File;
            if (file is null) return;

            // Read file content
            using var stream = file.OpenReadStream(maxAllowedSize: 500_000_000);
            using var reader = new StreamReader(stream);
            var content = await reader.ReadToEndAsync();

            // Call service to upload events
            var (success, batchTimes) = await UploadJsonService.UploadEventsAsync(content, CypherQuery);

            var fileName = $"BatchTimes_{DateTime.UtcNow:yyyy-MM-dd_HH-mm-ss}.log";
            var folder = Path.Combine(Env.WebRootPath, "Logs");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var logFilePath = Path.Combine(folder, fileName);

            var sb = new StringBuilder();
            sb.AppendLine($"Upload started: {DateTime.UtcNow:O}");
            sb.AppendLine($"Total batches: {batchTimes.Count}");

            for (int i = 0; i < batchTimes.Count; i++)
                sb.AppendLine($"Batch {i + 1}: {batchTimes[i].TotalSeconds:F2} seconds");

            sb.AppendLine($"Upload {(success ? "succeeded" : "failed")} at {DateTime.UtcNow:O}");
            sb.AppendLine(new string('-', 50));

            await File.AppendAllTextAsync(logFilePath, sb.ToString());

            times.Clear();
            times.AddRange(batchTimes);

            UploadMessage = success ? "File processed successfully!" : "File processing failed!";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
