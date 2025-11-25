
using AMP.Domain.Contracts;
using AMP.Domain.Entities;
using ErrorOr;
using MediatR;
using System.Text.Json;

namespace AMP.Application.Events;

public sealed record UploadEventCommand(string Json, string query) : IRequest<ErrorOr<(bool, List<TimeSpan>)>>;

internal sealed class UploadEventCommandHandler : IRequestHandler<UploadEventCommand, ErrorOr<(bool, List<TimeSpan>)>>
{
    private readonly IAmpEventRepository _eventRepository;

    // inject repository service
    public UploadEventCommandHandler(IAmpEventRepository eventRepository)
    {
        this._eventRepository = eventRepository;
    }

    public async Task<ErrorOr<(bool, List<TimeSpan>)>> Handle(UploadEventCommand request, CancellationToken cancellationToken)
    {
        int totalAffected = 0;
        const int batchSize = 100;
        var batch = new List<AMPEvent>();

        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(request.Json));
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Array) return (false, null);

        var arrayLength = root.EnumerateArray().Count();

        var timings = new List<TimeSpan>();
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        foreach (var item in root.EnumerateArray())
        {
            if (!item.TryGetProperty("Client", out var client) || client.ValueKind != JsonValueKind.Object)
                continue;

            //var to = item.TryGetProperty("Process", out var to1) ? to1.GetString()! : "Unknown";

            var to = item.GetProperty("To");   // Could contain multiple children

            JsonElement? process = null;
            JsonElement? file = null;
            JsonElement? service = null;
            JsonElement? autorun = null;

            // Output values
            string? processName = null;
            string? fileName = null;
            string? filePath = null;

            // Enumerate all children under "To"
            foreach (var child in to.EnumerateObject())
            {
                var name = child.Name;
                var value = child.Value;

                if (value.ValueKind != JsonValueKind.Object)
                    continue; // Skip invalid items

                switch (name)
                {
                    case "Process":
                        process = value;

                        // Safe extraction
                        if (value.TryGetProperty("Name", out var pn))
                            processName = pn.GetString();

                        // If process has file
                        if (value.TryGetProperty("File", out var pf) &&
                            pf.ValueKind == JsonValueKind.Object)
                        {
                            file = pf;
                            if (pf.TryGetProperty("Name", out var fn))
                                fileName = fn.GetString();

                            if (pf.TryGetProperty("Path", out var fp))
                                filePath = fp.GetString();
                        }
                        break;

                    case "File":
                        file = value;

                        if (value.TryGetProperty("Name", out var fn2))
                            fileName = fn2.GetString();

                        if (value.TryGetProperty("Path", out var fp2))
                            filePath = fp2.GetString();
                        break;

                    case "Service":
                        service = value;
                        break;

                    case "Autorun":
                        autorun = value;
                        break;

                    default:
                        // Unknown types safely ignored
                        break;
                }
            }

            var model = new AMPEvent(
                clientId: client.TryGetProperty("ID", out var cId) ? cId.GetString()! : "Unknown",
                eventId: item.TryGetProperty("FromChainId", out var evtId) ? evtId.GetString()! : "Unknown",
                @event: item.TryGetProperty("Event", out var evt) ? evt.GetString()! : "Unknown",
                trigger: item.TryGetProperty("Trigger", out var trg) ? trg.GetString()! : "Unknown",
                processName: processName!,
                fromChainId: item.TryGetProperty("FromChainId", out var fromId) ? fromId.GetString() ?? Guid.NewGuid().ToString() : Guid.NewGuid().ToString(),
                toChainId: item.TryGetProperty("ToChainId", out var toId) ? toId.GetString() ?? Guid.NewGuid().ToString() : Guid.NewGuid().ToString(),
                fromType: item.TryGetProperty("FromType", out var fType) ? fType.GetString() ?? "Unknown" : "Unknown",
                toType: item.TryGetProperty("ToType", out var tType) ? tType.GetString() ?? "Unknown" : "Unknown",
                timeStamp: item.TryGetProperty("@timestamp", out var ts) ? ts.GetString() ?? "Unknown" : "Unknown",
                filePath: filePath!,
                fileName: fileName!
            );

            batch.Add(model);

            // When we reach 100 items
            if (batch.Count >= batchSize)
            {
                stopwatch.Stop();

                // Store the time spent on this batch
                timings.Add(stopwatch.Elapsed);

                // Process batch
                totalAffected += await _eventRepository.CreateEventsAsync(batch, request.query);

                batch.Clear();

                // Restart timer for next 100 items
                stopwatch.Restart();
            }
        }

        // Process any remaining items
        if (batch.Count > 0)
        {
            stopwatch.Stop();
            timings.Add(stopwatch.Elapsed);

            totalAffected += await _eventRepository.CreateEventsAsync(batch, request.query);
        }


        // insert remaining items
        //if (batch.Count > 0)
        //    totalAffected += await _eventRepository.CreateEventsAsync(batch, request.query);

        foreach (var t in timings)
        {
            Console.WriteLine($"Batch took: {t.TotalSeconds:F2} sec");
        }

        return (totalAffected > 0, timings);
    }

}
