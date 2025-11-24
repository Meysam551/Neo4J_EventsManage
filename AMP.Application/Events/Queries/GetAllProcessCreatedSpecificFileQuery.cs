
using AMP.Application.Events;
using AMP.Domain.Contracts;
using ErrorOr;
using MediatR;
using Neo4j.Driver;

namespace AMP.Application;

public sealed record GetAllProcessCreatedSpecificFileQuery(string query, string SpecificFile, int Min) : IRequest<ErrorOr<IReadOnlyList<EventNodeDto>>>;

internal sealed class GetAllProcessCreatedSpecificFileQueryHandler : IRequestHandler<GetAllProcessCreatedSpecificFileQuery, ErrorOr<IReadOnlyList<EventNodeDto>>>
{
    private readonly IAmpEventRepository _ampEventRepository;

    public GetAllProcessCreatedSpecificFileQueryHandler(IAmpEventRepository ampEventRepository)
    {
        this._ampEventRepository = ampEventRepository;
    }

    public async Task<ErrorOr<IReadOnlyList<EventNodeDto>>> Handle(GetAllProcessCreatedSpecificFileQuery request, CancellationToken cancellationToken)
    {
        var nodes = await _ampEventRepository.GetAllProcessCreatedSpecificFile(request.query, request.SpecificFile, request.Min);
        if (nodes is null) return Error.NotFound(description: "No events found for the specified file.");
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
