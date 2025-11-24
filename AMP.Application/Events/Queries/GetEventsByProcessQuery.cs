
using AMP.Application.Events;
using AMP.Domain.Contracts;
using ErrorOr;
using MediatR;
using Neo4j.Driver;

namespace AMP.Application;

public sealed record GetEventsByProcessQuery(string Process, int Min = 10) : IRequest<ErrorOr<IEnumerable<EventNodeDto>>>;

internal sealed class GetEventsByProcessQueryHandler : IRequestHandler<GetEventsByProcessQuery, ErrorOr<IEnumerable<EventNodeDto>>>
{
    private readonly IAmpEventRepository _eventRepository;

    public GetEventsByProcessQueryHandler(IAmpEventRepository ampEventRepository)
    {
        this._eventRepository = ampEventRepository;
    }

    public async Task<ErrorOr<IEnumerable<EventNodeDto>>> Handle(GetEventsByProcessQuery request, CancellationToken cancellationToken)
    {
        var nodes = await _eventRepository.GetEventsByProcessAsync(request.Process, request.Min);
        if (nodes is null || !nodes.Any()) return Error.NotFound($"No registered node!");
        var result = nodes.Select(record => new EventNodeDto
        {
            ClientId = record["c"].As<string>(),
            FromChainId = record["fromNode"].As<string>(),
            ToChainId = record["toNode"].As<string>(),
            Event = record["e"].As<string>()
        });

        return ErrorOrFactory.From(result);
    }
}