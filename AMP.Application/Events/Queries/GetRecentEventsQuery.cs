
using AMP.Domain.Contracts;
using ErrorOr;
using MediatR;
using Neo4j.Driver;

namespace AMP.Application.Events;

public sealed record GetRecentEventsQuery(string query, int Min = 10) : IRequest<ErrorOr<IReadOnlyList<EventNodeDto>>>;
internal sealed class GetRecentEventsQueryHandler : IRequestHandler<GetRecentEventsQuery, ErrorOr<IReadOnlyList<EventNodeDto>>>
{
    private readonly IAmpEventRepository _eventRepository;

    public GetRecentEventsQueryHandler(IAmpEventRepository eventRepository)
    {
        this._eventRepository = eventRepository;
    }

    public async Task<ErrorOr<IReadOnlyList<EventNodeDto>>> Handle(GetRecentEventsQuery request, CancellationToken cancellationToken)
    {
        var nodes = await _eventRepository.GetRecentEventsAsync(request.query, request.Min);
        if (nodes is null || !nodes.Any()) return Error.NotFound($"No registered node!");
        IReadOnlyList<EventNodeDto> result = nodes.Select(record => new EventNodeDto
        {
            ClientId = record["c"].As<string>(),
            FromChainId = record["fromNode"].As<string>(),
            ToChainId = record["toNode"].As<string>(),
            Event = record["e"].As<string>()
        }).ToList();

        return ErrorOrFactory.From(result);
    }
}
