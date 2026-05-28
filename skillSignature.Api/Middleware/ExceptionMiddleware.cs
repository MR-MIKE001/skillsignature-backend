using skillSignature.Application.Common;
using skillSignature.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace skillSignature.Api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        { _next = next; _logger = logger; }

        public async Task InvokeAsync(HttpContext ctx)
        {
            try
            {
                await _next(ctx);
            }
            catch (Exception ex)
            {
                await HandleAsync(ctx, ex);
            }
        }

        private async Task HandleAsync(HttpContext ctx, Exception ex)
        {
            var (status, message) = ex switch
            {
                NotFoundException e => (HttpStatusCode.NotFound, e.Message),
                UnauthorizedException e => (HttpStatusCode.Unauthorized, e.Message),
                ConflictException e => (HttpStatusCode.Conflict, e.Message),
                _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred."),
            };

            // Log the full exception server-side — never expose stack traces to client
            if (status == HttpStatusCode.InternalServerError)
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

            ctx.Response.ContentType = "application/json";
            ctx.Response.StatusCode = (int)status;

            var response = ApiResponse<object>.Fail(message);
            var json = JsonSerializer.Serialize(response,
                               new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            await ctx.Response.WriteAsync(json);
        }
    }

}
