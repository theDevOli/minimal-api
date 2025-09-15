using MinimalApi.Infrastructure;
using MinimalApi.Infrastructure.Db;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using MinimalApi.Application;
using MinimalApi.Application.DTO;
using MinimalApi.Application.ServicesContracts;
using MinimalApi.Domain.Entity;
using MinimalApi.Application.Validator;
using MinimalApi.Application.Mapper;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Application.Utils;
using MinimalApi.Web.ModelView;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

#region  Builder
var builder = WebApplication.CreateBuilder(args);

var key = builder.Configuration.GetSection("Jwt")["Key"]?.ToString();

builder.Services.AddAuthentication(option =>
{
    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(option =>
{
    option.TokenValidationParameters = new()
    {
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});
builder.Services.AddAuthorization();
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Bearer {YOUR TOKEN}"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
{
    {
        new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
            },
            In = ParameterLocation.Header,
            Name = "Authorization",
            Scheme = "bearer"
        },
        Array.Empty<string>()
    }
});


});

builder.Services.AddDbContext<Context>(options =>
{
    options.UseMySql(
        builder.Configuration.GetConnectionString("MySql"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("MySql"))
    );
});

#endregion

var app = builder.Build();

#region Home
app.MapGet("/", () => Results.Redirect("/swagger")).AllowAnonymous().WithTags("Home");
#endregion

#region Administrators
app.MapPost("/administrators/login", async ([FromBody] LoginDTO dto, IAdministratorService administratorService) =>
{
    var admin = await administratorService.LoginAsync(dto);
    if (admin is null)
        return Results.Unauthorized();

    var token = Token.CreateToken(admin, key);

    return Results.Ok(new LoggedAdmin() { Email = admin.Email, Role = admin.Role, Token = token });
}).AllowAnonymous().WithTags("Administrator");

app.MapPost("/administrators", async ([FromBody] AdministratorDTO dto, IAdministratorService administratorService) =>
{
    var error = dto.GetError();
    if (error.IsNotValid)
        return Results.BadRequest(error);

    var admin = await administratorService.AddAdministratorAsync(dto);
    if (admin is null)
        return Results.StatusCode(500);

    return Results.Created("/administrators", admin.ToDTO());
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles="adm"})
.WithTags("Administrator");

app.MapGet("/administrators", async ([FromQuery] int page, int pageSize, IAdministratorService administratorService) =>
{
    var administrators = await administratorService.GetAdministratorsAsync(page, pageSize);

    return Results.Ok(administrators.ToDTO());
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles="adm"})
.WithTags("Administrator");

app.MapGet("/administrators/{id}", async ([FromQuery] Guid id, IAdministratorService administratorService) =>
{
    var administrator = await administratorService.GetAdministratorByIdAsync(id);
    if (administrator is null)
        return Results.NotFound();

    return Results.Ok(administrator.ToDTO());
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles="adm"})
.WithTags("Administrator");
#endregion

#region Vehicle

app.MapGet("/vehicles", async ([FromQuery] int page, int pageSize, string? name, string? brand, IVehicleService vehicleService) =>
{
    var vehicles = await vehicleService.GetVehiclesAsync(page, pageSize, name, brand);

    return Results.Ok(vehicles);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles="adm,editor"})
.WithTags("Vehicle");

app.MapGet("/vehicles/{id}", async ([FromRoute] Guid id, IVehicleService vehicleService) =>
{
    var vehicles = await vehicleService.GetVehicleByIdAsync(id);
    if (vehicles is null)
        return Results.NotFound();

    return Results.Ok(vehicles);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles="adm,editor"})
.WithTags("Vehicle");

app.MapPut("/vehicles/{id}", async ([FromBody] Vehicle updateVehicle, [FromRoute] Guid id, IVehicleService vehicleService) =>
{
    var errors = updateVehicle.GetErrors(id);
    if (errors.IsNotValid)
        return Results.BadRequest(errors);

    var vehicles = await vehicleService.UpdateVehicleAsync(updateVehicle);
    if (vehicles is null)
        return Results.NotFound();

    return Results.Ok(vehicles);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles="adm"})
.WithTags("Vehicle");

app.MapDelete("/vehicles/{id}", async ([FromRoute] Guid id, IVehicleService vehicleService) =>
{

    var isDeleted = await vehicleService.DeleteVehicleAsync(id);
    if (!isDeleted)
        return Results.Conflict();

    return Results.NoContent();
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles="adm"})
.WithTags("Vehicle");

app.MapPost("/vehicles", async ([FromBody] VehicleDTO dto, IVehicleService vehicleService) =>
{
    var errors = dto.GetErrors();
    if (errors.IsNotValid)
        return Results.BadRequest(errors);

    var vehicle = await vehicleService.AddVehicleAsync(dto);
    if (vehicle is not null)
        return Results.Created("/vehicles", vehicle);

    return Results.StatusCode(500);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles="adm,editor"})
.WithTags("Vehicle");
#endregion

#region App
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.Run();

#endregion