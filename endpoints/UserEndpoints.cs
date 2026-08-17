using Course1.Filter;
using Course1.Models;

public static class UserEndpoints
{
    public static void MapUserEndpoint(this WebApplication app)
    {
        app.MapPost("/signup", async (IUserService userService, CreateUserDTO data) =>
        {
            var token = await userService.CreateUser(data);
            return Results.Created($"/auth/{token}", new { token });
        }).AddEndpointFilter<ValidationFilter<CreateUserDTO>>().WithName("CreateUser");

        app.MapPost("/login", async (IUserService userService, LoginUserDTO data) =>
        {
            var token = await userService.GetLogin(data.Email, data.Password);
            return token is null ? Results.Unauthorized() : Results.Ok(token);
        }).AddEndpointFilter<ValidationFilter<LoginUserDTO>>().WithName("loginUser");
    }
}