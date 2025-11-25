using AMP.Domain.Contracts;
using AMP.Domain.Entities;
using ErrorOr;
using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AMP.Application.Events;

public sealed record CreateEventCommand(string JsonFilePath, string Query) : IRequest<ErrorOr<bool>>;

public sealed class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, ErrorOr<bool>>
{
    private readonly IAmpEventRepository _ampEventRepository;

    public CreateEventCommandHandler(IAmpEventRepository ampEventRepository)
    {
        _ampEventRepository = ampEventRepository;
    }

    public async Task<ErrorOr<bool>> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        int totalAffected = 0;
        const int batchSize = 2;
        var batch = new List<AMPEvent>();

        // Open the JSON file as a stream
        using var fs = File.OpenRead(request.JsonFilePath);
        using var sr = new StreamReader(fs);
        using var reader = new JsonTextReader(sr);

        reader.SupportMultipleContent = true; // allow multiple top-level JSON objects

        while (await reader.ReadAsync(cancellationToken))
        {
            if (reader.TokenType == JsonToken.StartObject)
            {
                // Load single JSON object
                var item = await JObject.LoadAsync(reader, cancellationToken);

                if (!item.TryGetValue("Client", out var clientToken) || clientToken.Type != JTokenType.Object)
                    continue;

                var client = (JObject)clientToken;

                var model = new AMPEvent(
                    clientId: client.TryGetValue("ID", out var cId) ? cId.ToString() : "Unknown",
                    eventId: item.TryGetValue("EventID", out var evtId) ? evtId.ToString() : "Unknown",
                    @event: item.TryGetValue("Event", out var evt) ? evt.ToString() : "Unknown",
                    trigger: item.TryGetValue("Trigger", out var trg) ? trg.ToString() : "Unknown",
                    processName: item.TryGetValue("ProcessName", out var pName) ? pName.ToString() : "Unknown",
                    fromChainId: item.TryGetValue("FromChainId", out var fromId) ? fromId.ToString() ?? Guid.NewGuid().ToString() : Guid.NewGuid().ToString(),
                    toChainId: item.TryGetValue("ToChainId", out var toId) ? toId.ToString() ?? Guid.NewGuid().ToString() : Guid.NewGuid().ToString(),
                    fromType: item.TryGetValue("FromType", out var fType) ? fType.ToString() ?? "Unknown" : "Unknown",
                    toType: item.TryGetValue("ToType", out var tType) ? tType.ToString() ?? "Unknown" : "Unknown",
                    timeStamp: item.TryGetValue("@timestamp", out var ts) ? ts.ToString() ?? "Unknown" : "Unknown",
                    filePath: "",
                    fileName: ""
                );

                batch.Add(model);

                // Batch is full → insert asynchronously
                if (batch.Count >= batchSize)
                {
                    totalAffected += await _ampEventRepository.CreateEventsAsync(batch, request.Query);
                    batch.Clear();
                }
            }
        }

        // Insert remaining events
        if (batch.Count > 0)
            totalAffected += await _ampEventRepository.CreateEventsAsync(batch, request.Query);

        return totalAffected > 0;
    }
}
