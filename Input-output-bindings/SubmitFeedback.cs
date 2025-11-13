using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace Input_output_bindings;

public class SubmitFeedback
{
    private readonly ILogger<SubmitFeedback> _logger;

    public SubmitFeedback(ILogger<SubmitFeedback> logger)
    {
        _logger = logger;
    }

    [Function("SubmitFeedback")]
    public async Task<FeedbackEntry> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        // Read the request body
        var feedbackContent = await req.ReadAsStringAsync();
        // Prepare the content to be written to the blob
        string blobContent = $"Feedback Received at: {DateTime.UtcNow}: \n{feedbackContent}\n";

        // Return the FeedbackEntry object which includes the blob content and other properties
        return new FeedbackEntry
        {
            Content = blobContent,
            SubmittedAt = DateTime.UtcNow,
            HttpResponse = req.CreateResponse(System.Net.HttpStatusCode.OK)
        };

    }
}

// FeedbackEntry class to hold the blob output and other properties
public class FeedbackEntry
{
    // Output binding to Blob Storage container named "feedbackcontainer2" blob named with a random GUID
    [BlobOutput("feedbackcontainer2/{rand-guid}.txt")]
    public string Content { get; set; }
    public DateTime SubmittedAt { get; set; }
    public HttpResponseData HttpResponse { get; set; }

}