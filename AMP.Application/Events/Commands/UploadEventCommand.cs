using AMP.Domain.Contracts;
using AMP.Domain.Entities;
using ErrorOr;
using MediatR;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace AMP.Application.Events;

public sealed record UploadEventCommand(string Json, string query) : IRequest<ErrorOr<(bool, List<TimeSpan>)>>;

internal sealed class UploadEventCommandHandler : IRequestHandler<UploadEventCommand, ErrorOr<(bool, List<TimeSpan>)>>  
{
    private readonly IAmpEventRepository _eventRepository;
    private readonly ILogger<UploadEventCommandHandler> _logger;

    // inject repository service and logger
    public UploadEventCommandHandler(IAmpEventRepository eventRepository, ILogger<UploadEventCommandHandler> logger)
    {
        _eventRepository = eventRepository;
        _logger = logger;
    }

    public async Task<ErrorOr<(bool, List<TimeSpan>)>> Handle(UploadEventCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Json))
        {
            _logger.LogWarning("Empty JSON payload in {Command}", nameof(UploadEventCommand));
            return (false, new List<TimeSpan>());
        }

        int totalAffected = 0;
        const int batchSize = 100;
        var batch = new List<AMPEvent>(batchSize);

        try
        {
            using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(request.Json));
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Array)
            {
                _logger.LogWarning("Expected JSON array root in {Command}", nameof(UploadEventCommand));
                return (false, new List<TimeSpan>());
            }

            var timings = new List<TimeSpan>();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            static string GetStringOrDefault(JsonElement elem, string name, string defaultValue = "Unknown")
            {
                if (elem.ValueKind == JsonValueKind.Object && elem.TryGetProperty(name, out var prop))
                {
                    if (prop.ValueKind == JsonValueKind.String)
                        return prop.GetString() ?? defaultValue;

                    // For numbers/objects, use raw text
                    return prop.ToString();
                }
                return defaultValue;
            }

            foreach (var item in root.EnumerateArray())
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (!item.TryGetProperty("Client", out var client) || client.ValueKind != JsonValueKind.Object)
                    continue;

                var model = new AMPEvent(
                    clientId: GetStringOrDefault(client, "ID"),
                    eventId: GetStringOrDefault(item, "EventID"),
                    @event: GetStringOrDefault(item, "Event"),
                    trigger: GetStringOrDefault(item, "Trigger"),
                    processName: GetStringOrDefault(item, "Name"),
                    fromChainId: GetStringOrDefault(item, "FromChainId", Guid.NewGuid().ToString()),
                    toChainId: GetStringOrDefault(item, "ToChainId", Guid.NewGuid().ToString()),
                    fromType: GetStringOrDefault(item, "FromType"),
                    toType: GetStringOrDefault(item, "ToType"),
                    @timeStamp: GetStringOrDefault(item, "@timestamp")
                );

                batch.Add(model);

                if (batch.Count >= batchSize)
                {
                    stopwatch.Stop();
                    timings.Add(stopwatch.Elapsed);

                    // Allow repository to be awaited with cancellation cooperative checks
                    totalAffected += await _eventRepository.CreateEventsAsync(batch, request.query);

                    batch.Clear();
                    stopwatch.Restart();
                }
            }

            // Process remaining items
            if (batch.Count > 0)
            {
                stopwatch.Stop();
                timings.Add(stopwatch.Elapsed);

                totalAffected += await _eventRepository.CreateEventsAsync(batch, request.query);
                batch.Clear();
            }

            foreach (var t in timings)
                _logger.LogInformation("Batch processed in {Seconds:F2} sec", t.TotalSeconds);

            return (totalAffected > 0, timings);
        }
        catch (JsonException jex)
        {
            _logger.LogError(jex, "Failed to parse JSON in {Command}", nameof(UploadEventCommand));
            return (false, new List<TimeSpan>());
        }
    }
}
