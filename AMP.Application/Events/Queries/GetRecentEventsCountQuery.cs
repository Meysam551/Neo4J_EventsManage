
using AMP.Domain.Contracts;
using ErrorOr;
using MediatR;

namespace AMP.Application;

public sealed record GetRecentEventsCountQuery(int Min = 10) : IRequest<ErrorOr<long>>;

internal sealed class GetRecentEventsCountQueryHandler : IRequestHandler<GetRecentEventsCountQuery, ErrorOr<long>>
{
    private readonly IAmpEventRepository _ampEventRepository;

    public GetRecentEventsCountQueryHandler(IAmpEventRepository ampEventRepository)
    {
        this._ampEventRepository = ampEventRepository;
    }
    public async Task<ErrorOr<long>> Handle(GetRecentEventsCountQuery request, CancellationToken cancellationToken)
    {
        var result = await _ampEventRepository.GetRecentEventsCountAsync(request.Min);
        return ErrorOrFactory.From(result);
    }
}