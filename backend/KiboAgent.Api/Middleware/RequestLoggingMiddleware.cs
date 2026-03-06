using System.Diagnostics;

namespace KiboAgent.Api.Middleware;

/// <summary>
/// Logs all incoming requests with timing information for observability.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString("N")[..8];

        _logger.LogInformation(
            "[{RequestId}] {Method} {Path} — Started",
            requestId, context.Request.Method, context.Request.Path);

        try
        {
            await _next(context);
            sw.Stop();

            _logger.LogInformation(
                "[{RequestId}] {Method} {Path} — {StatusCode} in {ElapsedMs}ms",
                requestId, context.Request.Method, context.Request.Path,
                context.Response.StatusCode, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex,
                "[{RequestId}] {Method} {Path} — FAILED in {ElapsedMs}ms",
                requestId, context.Request.Method, context.Request.Path,
                sw.ElapsedMilliseconds);
            throw;
        }
    }
}
