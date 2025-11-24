using AMP.Application;
using AMP.Application.Events;
using AMP.Shared.enums;
using ErrorOr;
using MediatR;

namespace AMP.BlazorUI.Services
{
    public interface IExecuteCypherQueryService
    {
        Task<IEnumerable<EventNodeDto>> ExecuteQueryAsync(QueryType queryType, string query, string fileName, string clientId, int min);
    }

    internal class ExecuteCypherQueryService : IExecuteCypherQueryService
    {
        private readonly IMediator _mediator;

        public ExecuteCypherQueryService(IMediator mediator)
        {
            this._mediator = mediator;
        }

        public async Task<IEnumerable<EventNodeDto>> ExecuteQueryAsync(QueryType queryType, string query = "", string fileName = "", string clientId = "", int min = 10)
        {
            try
            {
                ErrorOr<IReadOnlyList<EventNodeDto>> result = queryType switch
                {
                    QueryType.GetAllRecentProcess =>
                        await _mediator.Send(new GetRecentEventsQuery(query, min)),

                    QueryType.GetAllProcessByClient =>
                        await _mediator.Send(new GetEventsByClientQuery(query, clientId, min)),

                    QueryType.GetAllProcessCreatedSpecificFile =>
                        await _mediator.Send(new GetAllProcessCreatedSpecificFileQuery(query, fileName, min)),

                    QueryType.GetAllReadedFiles =>
                        await _mediator.Send(new GetAllReadedFilesQuery(query, min)),

                    _ => throw new ArgumentOutOfRangeException(nameof(queryType))
                };


                if (result.IsError) return null;
                var nodes = new List<EventNodeDto>();
                foreach (var item in result.Value)
                {
                    nodes.Add(new EventNodeDto { ClientId = item.ClientId, ProcessName = item.ProcessName, Timestamp = Convert.ToDateTime(item.Timestamp) });
                }
                return nodes;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
