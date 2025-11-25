
using AMP.Application.Events;
using AMP.Domain.Contracts;
using ErrorOr;
using MediatR;
using Neo4j.Driver;

namespace AMP.Application;

public sealed record GetEventsByClientQuery(string query, string ClientId, int Min = 10) : IRequest<ErrorOr<IReadOnlyList<EventNodeDto>>>;

internal sealed class GetEventsByClientQueryHandler : IRequestHandler<GetEventsByClientQuery, ErrorOr<IReadOnlyList<EventNodeDto>>>
{
    private readonly IAmpEventRepository _ampEventRepository;

    public GetEventsByClientQueryHandler(IAmpEventRepository ampEventRepository)
    {
        this._ampEventRepository = ampEventRepository;
    }

    public async Task<ErrorOr<IReadOnlyList<EventNodeDto>>> Handle(GetEventsByClientQuery request, CancellationToken cancellationToken)
    {
        var nodes = await _ampEventRepository.GetEventsByClientAsync(request.query, request.ClientId, request.Min);
        if (nodes is null) return Error.NotFound(description: "No events found for the client");
        IReadOnlyList<EventNodeDto> list = nodes.Select(record => new EventNodeDto
        {
            ClientId = record["ClientId"].As<string>(),
            ProcessGuid = record["ProcessGuid"].As<string>(),
            Timestamp = record["EventTimestamp"].As<DateTime>()
        }).ToList();
        return ErrorOrFactory.From(list);
    }
}