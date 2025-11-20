using System;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace QueueTrigger_Demo;

public class QueueInputOutputFunction
{
    private readonly ILogger<QueueInputOutputFunction> _logger;

    public QueueInputOutputFunction(ILogger<QueueInputOutputFunction> logger)
    {
        _logger = logger;
    }

    [Function(nameof(QueueInputOutputFunction))]
    [QueueOutput("output-queue")]
    public string[] Run([QueueTrigger("input-queue")] Album myQueueItem, FunctionContext context)
    {
        // Use a string array to return more than one message.
        string[] messages = {
        $"Album name = {myQueueItem.Name}",
        $"Album songs = {myQueueItem.Songs}"};

        _logger.LogInformation("{msg1},{msg2}", messages[0], messages[1]);

        // Queue Output messages
        return messages;
    }

    public class Album
    {
        public string Name { get; set; }
        public string[] Songs { get; set; }
    }
}