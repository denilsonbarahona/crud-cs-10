namespace Course1.Middlewares;

public class HandleErrorMiddleware(RequestDelegate next, ILogger<HandleErrorMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            // 1. registrar el error COMPLETO para vos (con stack trace, en el log)
            logger.LogError(ex, "Error no controlado en {Path}", context.Request.Path);

            // 2. responderle al cliente algo limpio y genérico (SIN detalles internos)
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                message = "Ocurrió un error interno. Intentá más tarde."
            });
        }
    }
}