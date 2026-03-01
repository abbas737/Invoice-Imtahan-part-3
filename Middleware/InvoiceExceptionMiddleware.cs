using System.Net;
using System.Text.Json;


namespace ASP.NET_imtahan_Project.Middleware;

public class InvoiceExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<InvoiceExceptionMiddleware> _logger;

    public InvoiceExceptionMiddleware(
        RequestDelegate next,
        ILogger<InvoiceExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (FluentValidation.ValidationException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            var errors = ex.Errors.Select(e => new
            {
                e.PropertyName,
                e.ErrorMessage
            });

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(errors));
        }
        catch (Exception ex)
        {
            // Exception-u log et
            _logger.LogError(ex, "Unhandled exception occurred while processing request");

            // Client-a 500 qaytar
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(new
                {
                    message = "Internal Server Error",
                    detail = ex.Message // optional: development zamanı exception mesajını da göstərmək olar
                })
            );
        }
    }
}