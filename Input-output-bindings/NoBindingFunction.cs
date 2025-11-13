using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Input_output_bindings;

public class NoBindingFunction
{
    private readonly ILogger<NoBindingFunction> _logger;
    private readonly IConfiguration _configuration;

    public NoBindingFunction(IConfiguration configuration, ILogger<NoBindingFunction> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    [Function("NoBindingFunction")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequest req, ILogger log)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        string connectionString = _configuration["AzureWebJobsStorage"];
        string containerName = "feedbackcontainer";
        string blobName = Guid.NewGuid().ToString() + ".txt";


        BlobContainerClient container = new BlobContainerClient(connectionString, containerName);
        container.CreateIfNotExists();

        BlobClient blob = container.GetBlobClient(blobName);

        await blob.UploadAsync(req.Body);

        return new OkObjectResult("");
    }
}