using System.Net;
using System.Text.Json;
using ProductService.Models.Common;

namespace ProductService.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate                    _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception on {Method} {Path}: {Message}",
                context.Request.Method, context.Request.Path, ex.Message);

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            ArgumentException    => (HttpStatusCode.BadRequest,           exception.Message),
            KeyNotFoundException => (HttpStatusCode.NotFound,             exception.Message),
            InvalidOperationException => (HttpStatusCode.BadRequest,      exception.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized,  exception.Message),
            _                    => (HttpStatusCode.InternalServerError,  "An unexpected error occurred. Please try again later.")
        };

        var response = new ApiResponse<object>
        {
            Success    = false,
            Message    = message,
            StatusCode = (int)statusCode,
            Errors     = new List<string> { exception.Message }
        };

        context.Response.StatusCode = (int)statusCode;

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}
