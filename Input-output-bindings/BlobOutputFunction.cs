using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Input_output_bindings;

public class BlobOutputFunction
{
    private readonly ILogger<BlobOutputFunction> _logger;

    public BlobOutputFunction(ILogger<BlobOutputFunction> logger)
    {
        _logger = logger;
    }

    [Function("BlobOutputFunction")]
    // Output binding to Blob Storage container namaed "feedbackcontainer1" blob named with a random GUID
    [BlobOutput("feedbackcontainer1/{rand-guid}.txt")] 
    public async Task<string> RunAsync([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        // Read the request body and return it to be written to the blob
        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        return requestBody;
    }
}