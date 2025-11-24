
using AMP.Domain.Entities;
using Neo4j.Driver;

namespace AMP.Domain.Contracts;

public interface IAmpEventRepository
{
    Task<int> CreateEventsAsync(IReadOnlyList<AMPEvent> events, string query);
    Task<IEnumerable<IRecord>> GetRecentEventsAsync();

    Task<IEnumerable<IRecord>> GetRecentEventsAsync(string query, int minutes = 10);
    Task<long> GetRecentEventsCountAsync(int minutes = 10);
    Task<IEnumerable<IRecord>> GetRecentEventsDetailedAsync(int minutes = 10);
    Task<IEnumerable<AMPEvent>> GetEventsByClientAsync(string query, string clientId, int minutes = 10);
    Task<IEnumerable<IRecord>> GetEventsByProcessAsync(string processGuid, int minutes = 10);
    Task<IEnumerable<IRecord>> GetAllProcessCreatedUniqFile(int minutes = 10);
    Task<IEnumerable<IRecord>> GetAllProcessCreatedSpecificFile(string query, string filePath, int minutes = 10);
    Task<IReadOnlyList<AMPEvent>> GetAllReadedFiles(string query, int minutes = 10);
}