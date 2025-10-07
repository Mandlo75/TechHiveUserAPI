using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Text;
using System.Threading.Tasks;

public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Log Request
        context.Request.EnableBuffering();
        var requestBody = await new StreamReader(context.Request.Body).ReadToEndAsync();
        context.Request.Body.Position = 0;

        _logger.LogInformation("Incoming Request: {method} {path} | Body: {body}",
            context.Request.Method,
            context.Request.Path,
            requestBody);

        // Capture Response
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
        var timestamp = DateTime.UtcNow.ToString("o"); // ISO 8601 format
        context.Response.Body.Seek(0, SeekOrigin.Begin);

       _logger.LogInformation("Incoming Request at {timestamp}: {method} {path} | Body: {body}",
    timestamp, context.Request.Method, context.Request.Path, requestBody);

_logger.LogInformation("Outgoing Response at {timestamp}: {method} {path} | Status: {statusCode} | Body: {body}",
    timestamp, context.Request.Method, context.Request.Path, context.Response.StatusCode, responseText);


        await responseBody.CopyToAsync(originalBodyStream);
    }
}
