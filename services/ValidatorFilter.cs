namespace Course1.Filter;

using FluentValidation;

public class ValidationFilter<T>(IValidator<T> validator) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var target = context.Arguments.OfType<T>().FirstOrDefault();
        if (target is null)
        {
            return Results.Problem("not empty params allowed", statusCode: 500);
        }

        var result = await validator.ValidateAsync(target);

        if (!result.IsValid)
        {
            return Results.ValidationProblem(result.ToDictionary());
        }
        return await next(context);
    }
}

