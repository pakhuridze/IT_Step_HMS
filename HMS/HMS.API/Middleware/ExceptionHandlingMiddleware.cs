using System.Net;
using System.Text.Json;
using HMS.Application.Models;

namespace HMS.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // ვცდილობთ მოთხოვნის ჩვეულებრივად შესრულებას
            await _next(context);
        }
        catch (Exception ex)
        {
            // თუ სადმე შეცდომა მოხდა, ვიჭერთ აქ
            _logger.LogError(ex, "მოხდა გაუთვალისწინებელი შეცდომა.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // ვუთითებთ, რომ პასუხი უნდა იყოს JSON ფორმატის
        context.Response.ContentType = "application/json";
        // ვუთითებთ HTTP სტატუსს (500 Internal Server Error)
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        // ვქმნით ჩვენს სტანდარტულ პასუხს
        var response = BaseResponse<string>.FailureResponse($"სერვერის შეცდომა: {exception.Message}");

        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var json = JsonSerializer.Serialize(response, jsonOptions);

        return context.Response.WriteAsync(json);
    }
}