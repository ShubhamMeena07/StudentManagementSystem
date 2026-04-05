using System.Net;
using System.Text.Json;

namespace StudentManagementSystem.Middleware
{
    // Middleware sits in the "pipeline" — every request passes through it.
    // This one catches ANY unhandled exception in your app and returns
    // a clean, consistent JSON error response instead of a crash page.
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;        // The next middleware in the pipeline
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // This method is called for EVERY HTTP request
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Try to proceed to the next middleware/controller
                await _next(context);
            }
            catch (Exception ex)
            {
                // Something went wrong — handle it gracefully
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // Map exception types to HTTP status codes
            var (statusCode, message) = exception switch
            {
                ArgumentException => (HttpStatusCode.BadRequest, exception.Message),
                InvalidOperationException => (HttpStatusCode.Conflict, exception.Message),
                UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Access denied."),
                KeyNotFoundException => (HttpStatusCode.NotFound, exception.Message),
                _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again later.")
            };

            context.Response.StatusCode = (int)statusCode;

            var errorResponse = new
            {
                StatusCode = (int)statusCode,
                Message = message,
                Timestamp = DateTime.UtcNow
            };

            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse, jsonOptions));
        }
    }
}