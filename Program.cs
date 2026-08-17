using Course1.Endpoints;
using Course1.Middlewares;



DotNetEnv.Env.Load();
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCors();
builder.Services.AddSwaggerGen();
//. inyeccion de dependencias
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddValidator();
builder.Services.AddAuthorization(); 
builder.Services.AddJwtCollection(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(p =>
{
    p.AllowAnyHeader();
    p.AllowAnyOrigin();
});

app.UseHttpsRedirection();
/// aqui van los custom middleware
app.UseMiddleware<HandleErrorMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

// routes
app.MapWeatherEndpoints();
app.MapUserEndpoint();

app.Run();


