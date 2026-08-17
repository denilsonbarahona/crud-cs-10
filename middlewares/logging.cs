namespace Course1.Middlewares;

public class RequestLoggingMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path;
        Console.WriteLine($"path : {path}");
        await _next(context);
        Console.WriteLine($"response : {context.Response.StatusCode}");
    }
}