
using AMP.Application.Events;
using AMP.Domain.Contracts;
using ErrorOr;
using MediatR;

namespace AMP.Application;

public sealed record GetEventsByClientQuery(string query, string ClientId, int Min = 10) : IRequest<ErrorOr<IReadOnlyList<EventNodeDto>>>;

internal sealed class GetEventsByClientQueryHandler : IRequestHandler<GetEventsByClientQuery, ErrorOr<IReadOnlyList<EventNodeDto>>>
{
    private readonly IAmpEventRepository _ampEventRepository;

    public GetEventsByClientQueryHandler(IAmpEventRepository ampEventRepository)
    {
        this._ampEventRepository = ampEventRepository;
    }

    public async Task<ErrorOr<IReadOnlyList<EventNodeDto>>> Handle(
        GetEventsByClientQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _ampEventRepository.GetEventsByClientAsync(
            request.query,
            request.ClientId,
            request.Min);

        if (result is null || !result.Any())
            return Error.NotFound("No events found for the client");

        IReadOnlyList<EventNodeDto> list = result
            .Select(x => new EventNodeDto
            {
                ClientId = x.ClientId,
                ProcessName = x.ProcessName,
                Timestamp = Convert.ToDateTime(x.Timestamp)
            })
            .ToList();

        return ErrorOrFactory.From(list);
    }

}