using System.Net;

namespace LocalReviewClaw.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ArgumentException ex)
        {
            await WriteProblemAsync(context, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Request failed due to invalid operation.");
            await WriteProblemAsync(context, HttpStatusCode.BadGateway, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled request failure.");
            await WriteProblemAsync(context, HttpStatusCode.InternalServerError, "An unexpected error occurred.");
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, HttpStatusCode statusCode, string detail)
    {
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsJsonAsync(new
        {
            type = "https://httpstatuses.com/" + (int)statusCode,
            title = statusCode.ToString(),
            status = (int)statusCode,
            detail
        });
    }
}
