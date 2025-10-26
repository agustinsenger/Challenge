using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Challenge
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            int status;
            string title;
            string detail;

            switch (ex)
            {
                case ArgumentNullException _:
                case ArgumentException _:
                    status = StatusCodes.Status400BadRequest;
                    title = "Solicitud inválida";
                    detail = ex.Message;
                    break;
                case KeyNotFoundException _:
                    status = StatusCodes.Status404NotFound;
                    title = "Recurso no encontrado";
                    detail = ex.Message;
                    break;
                case UnauthorizedAccessException _:
                    status = StatusCodes.Status401Unauthorized;
                    title = "No autorizado";
                    detail = ex.Message;
                    break;
                default:
                    status = StatusCodes.Status500InternalServerError;
                    title = "Error interno del servidor";
                    detail = _env.IsDevelopment() ? ex.Message : "Se ha producido un error interno. Inténtelo de nuevo más tarde.";
                    break;
            }

            _logger.LogError(ex, "Excepción no controlada en {Method} {Path}", context.Request.Method, context.Request.Path);

            var problem = new ProblemDetails
            {
                Type = status == StatusCodes.Status500InternalServerError ? "https://tools.ietf.org/html/rfc7231#section-6.6.1" : null,
                Title = title,
                Status = status,
                Detail = detail,
                Instance = context.Request.Path
            };

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = status;
            var payload = JsonSerializer.Serialize(problem, _jsonOptions);
            await context.Response.WriteAsync(payload);
        }
    }
}