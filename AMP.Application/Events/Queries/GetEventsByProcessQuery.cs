
using AMP.Application.Events;
using AMP.Domain.Contracts;
using ErrorOr;
using MediatR;
using Neo4j.Driver;

namespace AMP.Application;

public sealed record GetEventsByProcessQuery(string Process, int Min = 10) : IRequest<ErrorOr<IReadOnlyList<EventNodeDto>>>;

internal sealed class GetEventsByProcessQueryHandler : IRequestHandler<GetEventsByProcessQuery, ErrorOr<IReadOnlyList<EventNodeDto>>>
{
    private readonly IAmpEventRepository _eventRepository;

    public GetEventsByProcessQueryHandler(IAmpEventRepository ampEventRepository)
    {
        this._eventRepository = ampEventRepository;
    }

    public async Task<ErrorOr<IReadOnlyList<EventNodeDto>>> Handle(GetEventsByProcessQuery request, CancellationToken cancellationToken)
    {
        var nodes = await _eventRepository.GetEventsByProcessAsync(request.Process, request.Min);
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