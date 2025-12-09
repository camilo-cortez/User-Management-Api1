using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace WebApplication1.Middleware;

public sealed class RequestResponseLoggingMiddleware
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
        try
        {
            // Log request
            context.Request.EnableBuffering();
            var requestBody = await ReadRequestBodyAsync(context.Request);
            _logger.LogInformation("HTTP Request {Method} {Path}{QueryString} Headers: {Headers} Body: {Body}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString,
                context.Request.Headers,
                string.IsNullOrEmpty(requestBody) ? "<empty>" : requestBody);

            // Reset request body position for downstream middleware
            context.Request.Body.Position = 0;

            // Capture the response body
            var originalBodyStream = context.Response.Body;
            await using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            // Read response
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(context.Response.Body, Encoding.UTF8).ReadToEndAsync();
            context.Response.Body.Seek(0, SeekOrigin.Begin);

            _logger.LogInformation("HTTP Response {StatusCode} Headers: {Headers} Body: {Body}",
                context.Response.StatusCode,
                context.Response.Headers,
                string.IsNullOrEmpty(responseText) ? "<empty>" : responseText);

            // Copy the contents of the new memory stream (which contains the response) to the original stream.
            await responseBody.CopyToAsync(originalBodyStream);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An exception occurred in the request/response logging middleware.");
            // Re-throw so other middleware (e.g. exception handler) can process it.
            throw;
        }
    }

    private static async Task<string> ReadRequestBodyAsync(HttpRequest request)
    {
        request.Body.Seek(0, SeekOrigin.Begin);
        using var reader = new StreamReader(request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        return body;
    }
}
