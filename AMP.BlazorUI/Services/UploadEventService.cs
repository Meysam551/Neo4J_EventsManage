using AMP.Application.Events;
using MediatR;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AMP.BlazorUI.Services;

// Define a service contract for uploading events
public interface IUploadEventService
{
    // Uploads events from a file content string using a Cypher query
    // Returns a tuple:
    //  - success: indicates whether the operation succeeded
    //  - perBatchTimes: list of TimeSpan representing execution time for each batch
    Task<(bool success, List<TimeSpan> perBatchTimes)> UploadEventsAsync(string fileContent, string cypherQuery);
}

// Implementation of the IUploadEventService
internal class UploadEventService : IUploadEventService
{
    private readonly IMediator _mediator; // MediatR mediator to send commands to handlers

    // Constructor injection of the IMediator
    public UploadEventService(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Main method to upload events
    public async Task<(bool success, List<TimeSpan> perBatchTimes)> UploadEventsAsync(string fileContent, string cypherQuery)
    {
        var times = new List<TimeSpan>(); // Stores elapsed times per batch
        var stopwatch = new Stopwatch();  // Stopwatch to measure batch execution time

        JsonNode? root;
        try
        {
            // Parse the JSON file content
            root = JsonNode.Parse(fileContent);
        }
        catch
        {
            // If parsing fails, return false and empty times
            return (false, times);
        }

        // Ensure the root element is a JSON array
        if (root is not JsonArray jsonArray)
            return (false, times);

        const int batchSize = 100; // Number of events to process per batch
        var batch = new List<JsonNode>(); // Temporary list to hold a batch of events

        // Loop through each item in the JSON array
        foreach (var item in jsonArray)
        {
            if (item is not null)
            {
                batch.Add(item); // Add item to current batch
            }

            // If batch reached the defined size, send it
            if (batch.Count >= batchSize)
            {
                stopwatch.Restart(); // Start timing this batch

                var batchContent = JsonSerializer.Serialize(batch); // Serialize batch to JSON string

                // Send a command to MediatR handler with the batch and query
                var result = await _mediator.Send(new UploadEventCommand(batchContent, cypherQuery));

                if (!result.IsError)
                    times.Add(stopwatch.Elapsed); // Record time if no error occurred

                batch.Clear(); // Clear batch for next set of events
            }
        }

        // Handle the last batch if it contains fewer than batchSize items
        if (batch.Count > 0)
        {
            stopwatch.Restart();
            var batchContent = JsonSerializer.Serialize(batch);
            var result = await _mediator.Send(new UploadEventCommand(batchContent, cypherQuery));

            if (!result.IsError)
                times.Add(stopwatch.Elapsed);
        }

        // Return success = true (even if some batches failed) and the per-batch timings
        return (true, times);
    }
}


