using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;
using ProductService.API.Application.DTOs;

namespace ProductService.API.Middleware;

/// <summary>
/// Middleware for tracking HTTP request/response with Application Insights
/// </summary>
public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;
    private readonly TelemetryClient _telemetryClient;

    public RequestResponseLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestResponseLoggingMiddleware> logger,
        TelemetryClient telemetryClient)
    {
        _next = next;
        _logger = logger;
        _telemetryClient = telemetryClient;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;
        var request = context.Request;
        var response = context.Response;

        var properties = new Dictionary<string, string>
        {
            { "Method", request.Method },
            { "Path", request.Path },
            { "QueryString", request.QueryString.ToString() }
        };

        try
        {
            await _next(context);

            var duration = DateTime.UtcNow - startTime;
            properties.Add("StatusCode", response.StatusCode.ToString());
            properties.Add("Duration", duration.TotalMilliseconds.ToString());

            _logger.LogInformation(
                "HTTP {Method} {Path} responded with {StatusCode} in {Duration}ms",
                request.Method,
                request.Path,
                response.StatusCode,
                duration.TotalMilliseconds);

            _telemetryClient.TrackEvent("HTTP_Request", properties);
        }
        catch (Exception ex)
        {
            var duration = DateTime.UtcNow - startTime;
            properties.Add("Exception", ex.GetType().Name);
            properties.Add("ExceptionMessage", ex.Message);
            properties.Add("Duration", duration.TotalMilliseconds.ToString());

            _telemetryClient.TrackEvent("HTTP_Request_Error", properties);
            throw;
        }
    }
}
