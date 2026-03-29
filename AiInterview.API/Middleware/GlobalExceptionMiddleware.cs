using System.Text.Json;
using FluentValidation;

namespace AiInterview.API.Middleware;

public class GlobalExceptionMiddleware : IMiddleware
{
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(ILogger<GlobalExceptionMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        int statusCode;
        object response;

        switch (ex)
        {
            case KeyNotFoundException:
                statusCode = StatusCodes.Status404NotFound;
                response = new { error = "Not found", detail = ex.Message };
                _logger.LogWarning(ex, "Resource not found: {Message}", ex.Message);
                break;

            case UnauthorizedAccessException:
                statusCode = StatusCodes.Status401Unauthorized;
                response = new { error = "Unauthorized", detail = ex.Message };
                _logger.LogWarning(ex, "Unauthorized access: {Message}", ex.Message);
                break;

            case InvalidOperationException:
                statusCode = StatusCodes.Status400BadRequest;
                response = new { error = "Bad request", detail = ex.Message };
                _logger.LogWarning(ex, "Invalid operation: {Message}", ex.Message);
                break;

            case ValidationException validationEx:
                statusCode = StatusCodes.Status422UnprocessableEntity;
                response = new
                {
                    error = "Validation failed",
                    errors = validationEx.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
                };
                _logger.LogWarning("Validation failed: {Errors}", string.Join(", ", validationEx.Errors.Select(e => e.ErrorMessage)));
                break;

            case OperationCanceledException:
                statusCode = StatusCodes.Status408RequestTimeout;
                response = new { error = "Request was cancelled." };
                _logger.LogWarning("Request was cancelled.");
                break;

            default:
                statusCode = StatusCodes.Status500InternalServerError;
                response = new { error = "An unexpected error occurred." };
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
                break;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
}
