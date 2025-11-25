using AMP.Application.Events;
using AMP.BlazorUI.Services;
using AMP.Shared.enums;
using Microsoft.AspNetCore.Components;

namespace AMP.BlazorUI.Pages;

public partial class ReadGraphQuery
{
    private string FileName { get; set; } = string.Empty;
    private string ClientId { get; set; } = string.Empty;
    private int Min { get; set; } = 10;

    private QueryType? _selectedQueryType;
    private QueryType? SelectedQueryType
    {
        get => _selectedQueryType;
        set
        {
            _selectedQueryType = value;
            OnQueryTypeChanged();   // auto-run when dropdown changes
        }
    }
    private string QueryText { get; set; } = string.Empty;

    private List<TimeSpan> times = new();
    private string ReadedData = string.Empty;
    private bool IsLoading = false;

    private List<EventNodeDto> queryResult { get; set; } = default!;

    [Inject]
    private IExecuteCypherQueryService executeCypherQueryService { get; set; } = default!;

    private async Task ExecuteCyoherQuery()
    {
        var result = await executeCypherQueryService.ExecuteQueryAsync(SelectedQueryType!.Value, QueryText, FileName, ClientId, Min);
        queryResult = result.Take(10).ToList();
    }

    private void OnQueryTypeChanged()
    {
        if (SelectedQueryType is null)
        {
            QueryText = string.Empty;
            return;
        }

        QueryText = SelectedQueryType switch
        {
            QueryType.GetAllRecentProcess =>
                @"
                MATCH (c:Client)-[:HAS]->(p:Process)-[:EMITTED]->(e:FileCreated)-[:AFFECTED]->(f:File)
                WHERE datetime(e.timestamp) >= datetime() - duration({minutes: $minutes})
                RETURN
                    p.guid AS ProcessGuid,
                    p.name AS ProcessName,
                    e.timestamp AS Timestamp
                ORDER BY e.timestamp DESC
                ",

            QueryType.GetAllProcessByClient =>
                @"
                MATCH (c:Client {id: $clientId})-[:HAS]->(p:Process)-[:EMITTED]->(e:FileCreated)-[:AFFECTED]->(f:File)
                WHERE datetime(e.timestamp) >= datetime() - duration({minutes: $minutes})
                RETURN
                    c.id AS ClientId,
                    p.guid AS ProcessGuid,
                    e.id AS EventId,
                    e.timestamp AS EventTimestamp,
                    f.path AS FilePath
                ORDER BY e.timestamp DESC
                ",

            QueryType.GetAllProcessCreatedSpecificFile =>
                @"
                MATCH (p:Process)-[:EMITTED]->(e:FileCreated)-[:AFFECTED]->(f:File { path: $filePath })
                WHERE datetime(e.timestamp) >= datetime() - duration({ minutes: $minutes })
                RETURN
                    p.guid AS ProcessGuid,
                    p.name AS ProcessName,
                    e.timestamp AS Timestamp
                ORDER BY e.timestamp DESC
                ",

            QueryType.GetAllReadedFiles =>
                @"
                MATCH (p:Process)-[:EMITTED]->(e:FileCreated)-[:AFFECTED]->(f:File)
                WHERE datetime(e.timestamp) >= datetime() - duration({minutes: $minutes})
                RETURN
                    p.guid AS ProcessGuid,
                    p.name AS ProcessName,
                    e.timestamp AS Timestamp
                ORDER BY e.timestamp DESC
                ",

            _ => QueryText
        };
    }
}
