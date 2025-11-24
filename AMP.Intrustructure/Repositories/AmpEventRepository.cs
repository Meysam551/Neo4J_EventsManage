
using AMP.Domain.Contracts;
using AMP.Domain.Entities;
using AMP.Shared;
using Microsoft.Extensions.Options;
using Neo4j.Driver;

namespace AMP.Intrustructure;

public class AmpEventRepository : IAmpEventRepository
{
    private readonly IDriver _driver;
    private readonly string _database;
    private static bool _dbIsExists = false;

    public AmpEventRepository(IDriver driver, IOptions<Neo4jOptions> options)
    {
        this._driver = driver;
        this._database =  options.Value.Database;
    }

    private async Task CreateDatabaseIfNotExists(string dbName)
    {
        await using var session = _driver.AsyncSession(o => o.WithDatabase("system"));

        // check database existence
        var exists = await session.ExecuteReadAsync(async tx =>
        {
            var cursor = await tx.RunAsync(
                "SHOW DATABASES YIELD name WHERE name = $dbName RETURN name",
                new { dbName }
            );
            _dbIsExists = false;
            return await cursor.FetchAsync();
        });

        if (!exists)
        {
            // create database
            await session.ExecuteWriteAsync(async tx =>
            {
                await tx.RunAsync($"CREATE DATABASE `{dbName}`");
            });
            _dbIsExists = true;
        }
    }

    public async Task<int> CreateEventsAsync(IReadOnlyList<AMPEvent> batch, string query)
    {
        if (batch == null || batch.Count == 0)
            return 0;

        if (!_dbIsExists)
            await CreateDatabaseIfNotExists(_database);

        // Convert AMPEvent → dictionary for Neo4j (NO anonymous types)
        var neoBatch = batch.Select(x => new Dictionary<string, object>
        {
            ["clientId"] = x.ClientId,
            ["eventId"] = x.EventId,
            ["fromChainId"] = x.FromChainId,
            ["toChainId"] = x.ToChainId,
            ["fromType"] = x.FromType,
            ["toType"] = x.ToType,
            ["timestamp"] = x.Timestamp,
            ["processName"] = x.ProcessName  
        }).ToList();

        // Create parameters for UNWIND
        var parameters = new Dictionary<string, object>
        {
            ["batch"] = neoBatch
        };

        await using var session = _driver.AsyncSession(o => o.WithDatabase(_database));

        // One write transaction per batch
        return await session.ExecuteWriteAsync(async tx =>
        {
            var cursor = await tx.RunAsync(query, parameters);

            // Consume the result to finalize transaction
            await cursor.ConsumeAsync();

            return neoBatch.Count; // number of processed rows
        });
    }

    public async Task<IEnumerable<IRecord>> GetRecentEventsAsync()
    {
        //WHERE datetime(e.timestamp) >= datetime() - duration({ minutes: 10})
        var query = @"
        MATCH (c:Client)-[:HAS]->(p:Process)-[:EMITTED]->(e:FileCreated)-[:AFFECTED]->(f:File)
        RETURN e";

        var session = _driver.AsyncSession(o => o.WithDatabase(_database));
        try
        {
            var result = await session.RunAsync(query);
            return await result.ToListAsync();
        }
        finally
        {
            await session.CloseAsync();
        }
    }

    public async Task<IEnumerable<IRecord>> GetRecentEventsAsync(string query, int minutes = 10)
    {
        var session = _driver.AsyncSession(o => o.WithDatabase(_database));
        try
        {
            var result = await session.RunAsync(query, new { minutes });
            return await result.ToListAsync();
        }
        finally
        {
            await session.CloseAsync();
        }
    }

    public async Task<long> GetRecentEventsCountAsync(int minutes = 10)
    {
        var query = @"
        MATCH (c:Client)-[:HAS]->(p:Process)-[:EMITTED]->(e:FileCreated)-[:AFFECTED]->(f:File)
        WHERE datetime(e.timestamp) >= datetime() - duration({minutes: $minutes})
        RETURN count(e) AS affected";

        var session = _driver.AsyncSession(o => o.WithDatabase(_database));
        try
        {
            var result = await session.RunAsync(query, new { minutes });
            var record = await result.SingleAsync();
            return record["affected"].As<long>();
        }
        finally
        {
            await session.CloseAsync();
        }
    }

    public async Task<IEnumerable<IRecord>> GetRecentEventsDetailedAsync(int minutes = 10)
    {
        var query = @"
        MATCH (c:Client)-[:HAS]->(p:Process)-[:EMITTED]->(e:FileCreated)-[:AFFECTED]->(f:File)
        WHERE datetime(e.timestamp) >= datetime() - duration({minutes: $minutes})
        RETURN 
            c.id AS ClientId,
            p.guid AS ProcessGuid,
            e.id AS EventId,
            e.timestamp AS EventTimestamp,
            f.path AS FilePath
        ORDER BY e.timestamp DESC";

        var session = _driver.AsyncSession(o => o.WithDatabase(_database));
        try
        {
            var result = await session.RunAsync(query, new { minutes });
            return await result.ToListAsync();
        }
        finally
        {
            await session.CloseAsync();
        }
    }

    public async Task<IEnumerable<AMPEvent>> GetEventsByClientAsync(string query, string clientId, int minutes = 10)
    {
        var parameters = new
        {
            slientId = clientId,
            minutes = minutes
        };

        var session = _driver.AsyncSession(o => o.WithDatabase(_database));

        try
        {
            var cursor = await session.RunAsync(query, parameters);

            var events = new List<AMPEvent>();

            await cursor.ForEachAsync(record =>
            {
                var evt = new AMPEvent(
                    clientId: record["ClientId"].As<string>(),
                    processName: record["ProcessName"].As<string>(),
                    timeStamp: record["Timestamp"].As<string>()
                );

                events.Add(evt);
            });

            return events;
        }
        finally
        {
            await session.CloseAsync();
        }
    }

    public async Task<IEnumerable<IRecord>> GetEventsByProcessAsync(string processGuid, int minutes = 10)
    {
        var query = @"
        MATCH (c:Client)-[:HAS]->(p:Process {guid: $processGuid})-[:EMITTED]->(e:FileCreated)-[:AFFECTED]->(f:File)
        WHERE datetime(e.timestamp) >= datetime() - duration({minutes: $minutes})
        RETURN 
            c.id AS ClientId,
            p.guid AS ProcessGuid,
            e.id AS EventId,
            e.timestamp AS EventTimestamp,
            f.path AS FilePath
        ORDER BY e.timestamp DESC";

        var session = _driver.AsyncSession(o => o.WithDatabase(_database));
        try
        {
            var result = await session.RunAsync(query, new { processGuid, minutes });
            return await result.ToListAsync();
        }
        finally
        {
            await session.CloseAsync();
        }
    }

    public async Task<IEnumerable<IRecord>> GetAllProcessCreatedUniqFile(int minutes = 10)
    {
        var query = @"
            MATCH (p:Process)-[:EMITTED]->(e:FileCreated)-[:AFFECTED]->(f:File)
            WHERE datetime(e.timestamp) >= datetime() - duration({minutes: $minutes})
            RETURN 
                p.guid AS ProcessGuid,
                p.name AS ProcessName,
                e.id AS EventId,
                e.timestamp AS Timestamp,
                f.path AS FilePath
            ORDER BY e.timestamp DESC
            ";

        var session = _driver.AsyncSession(o => o.WithDatabase(_database));
        try
        {
            var result = await session.RunAsync(query, new { minutes });
            return await result.ToListAsync();
        }
        finally
        {
            await session.CloseAsync();
        }
    }

    public async Task<IEnumerable<IRecord>> GetAllProcessCreatedSpecificFile(string query, string filePath, int minutes = 10)
    {
        var parameters = new
        {
            filePath = filePath,
            minutes = minutes
        };

        var session = _driver.AsyncSession(o => o.WithDatabase(_database));

        try
        {
            var result = await session.RunAsync(query, parameters);

            //var events = new List<AMPEvent>();

            //await cursor.ForEachAsync(record =>
            //{
            //    var evt = new AMPEvent(
            //        clientId: record["ClientId"].As<string>(),
            //        processName: record["ProcessName"].As<string>(),
            //        timeStamp: record["Timestamp"].As<string>()
            //    );

            //    events.Add(evt);
            //});

            //return events;
            return await result.ToListAsync();
        }
        finally
        {
            await session.CloseAsync();
        }
    }


    public async Task<IReadOnlyList<AMPEvent>> GetAllReadedFiles(string query, int minutes = 10)
    {
        var parameters = new
        {
            minutes = minutes
        };

        var session = _driver.AsyncSession(o => o.WithDatabase(_database));

        try
        {
            var cursor = await session.RunAsync(query, parameters);

            var events = new List<AMPEvent>();

            await cursor.ForEachAsync(record =>
            {
                var evt = new AMPEvent(
                    clientId: record["ClientId"].As<string>(),
                    processName: record["ProcessName"].As<string>(),
                    timeStamp: record["Timestamp"].As<string>()
                );

                events.Add(evt);
            });

            return events;
        }
        finally
        {
            await session.CloseAsync();
        }
    }
}
