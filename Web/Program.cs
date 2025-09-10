using MinimalApi.Application.DTO;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost("/login", (LoginDTO dto) =>
{
    if (dto.Email != "admin@email.com"
        && dto.Email != "123456")
        return Results.Unauthorized();

    return Results.Ok("The user is authorized");
});

app.Run();
