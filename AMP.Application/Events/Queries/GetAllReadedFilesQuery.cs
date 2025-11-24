
using AMP.Application.Events;
using AMP.Domain.Contracts;
using ErrorOr;
using MediatR;

namespace AMP.Application;

public sealed record GetAllReadedFilesQuery(string query, int Min = 10) : IRequest<ErrorOr<IReadOnlyList<EventNodeDto>>>;

internal sealed class GetAllReadedFilesQueryHandler : IRequestHandler<GetAllReadedFilesQuery, ErrorOr<IReadOnlyList<EventNodeDto>>>
{
    private readonly IAmpEventRepository _eventRepository;

    public GetAllReadedFilesQueryHandler(IAmpEventRepository eventRepository)
    {
        this._eventRepository = eventRepository;
    }

    public async Task<ErrorOr<IReadOnlyList<EventNodeDto>>> Handle(
        GetAllReadedFilesQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _eventRepository.GetAllReadedFiles(request.query, request.Min);

        if (result is null || !result.Any())
            return Error.NotFound("No registered node!");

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