using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace WebApplication1.Middleware;

public sealed class TokenValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenValidationMiddleware> _logger;
    private readonly IConfiguration _configuration;

    public TokenValidationMiddleware(RequestDelegate next, ILogger<TokenValidationMiddleware> logger, IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Optionally skip validation for swagger and health endpoints
            var path = context.Request.Path.Value ?? string.Empty;
            if (path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/health", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue("Authorization", out var authHeaders))
            {
                _logger.LogWarning("Missing Authorization header for request {Method} {Path}", context.Request.Method, context.Request.Path);
                await ReturnUnauthorized(context);
                return;
            }

            var authHeader = authHeaders.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Invalid Authorization header format for request {Method} {Path}", context.Request.Method, context.Request.Path);
                await ReturnUnauthorized(context);
                return;
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("Empty bearer token for request {Method} {Path}", context.Request.Method, context.Request.Path);
                await ReturnUnauthorized(context);
                return;
            }

            // Validate token against configured value(s)
            // By default a development token of 'secret-token' is accepted if no configuration is provided.
            var expected = _configuration["ApiKey"];
            if (string.IsNullOrEmpty(expected)) expected = "secret-token";

            // Support comma separated list of valid tokens
            var validTokens = expected.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var isValid = Array.Exists(validTokens, t => string.Equals(t, token, StringComparison.Ordinal));

            if (!isValid)
            {
                _logger.LogWarning("Invalid token provided for request {Method} {Path}", context.Request.Method, context.Request.Path);
                await ReturnUnauthorized(context);
                return;
            }

            // Optionally attach token info to context for downstream use
            context.Items["ValidatedToken"] = token;

            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred in TokenValidationMiddleware for request {Method} {Path}", context.Request.Method, context.Request.Path);
            throw;
        }
    }

    private static async System.Threading.Tasks.Task ReturnUnauthorized(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        var payload = new { error = "Unauthorized" };
        var json = JsonSerializer.Serialize(payload);
        await context.Response.WriteAsync(json);
    }
}
