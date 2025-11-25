
using AMP.Application.Events;
using AMP.Domain.Contracts;
using ErrorOr;
using MediatR;
using Neo4j.Driver;

namespace AMP.Application;

public sealed record GetAllReadedFilesQuery(string query, int Min = 10) : IRequest<ErrorOr<IReadOnlyList<EventNodeDto>>>;

internal sealed class GetAllReadedFilesQueryHandler : IRequestHandler<GetAllReadedFilesQuery, ErrorOr<IReadOnlyList<EventNodeDto>>>
{
    private readonly IAmpEventRepository _eventRepository;

    public GetAllReadedFilesQueryHandler(IAmpEventRepository eventRepository)
    {
        this._eventRepository = eventRepository;
    }

    public async Task<ErrorOr<IReadOnlyList<EventNodeDto>>> Handle(GetAllReadedFilesQuery request, CancellationToken cancellationToken)
    {
        var nodes = await _eventRepository.GetAllReadedFiles(request.query, request.Min);
        if (nodes is null || !nodes.Any()) return Error.NotFound($"No registered node!");
        IReadOnlyList<EventNodeDto> list = nodes.Select(record => new EventNodeDto
        {
            ClientId = record["c"].As<string>(),
            FromChainId = record["fromNode"].As<string>(),
            ToChainId = record["toNode"].As<string>(),
            Event = record["e"].As<string>()
        }).ToList();

        return ErrorOrFactory.From(list);
    }
}