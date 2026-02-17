using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RestaurantReservation.API;
using RestaurantReservation.API.dto;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Repositories;
using RestaurantReservation.Db.Utils;

var builder = WebApplication.CreateBuilder(args);

#region Configure Services

// Add services to the container.
builder.Services.AddDbContext<RestaurantReservationCoreContext>();
builder.Services.AddScoped<ReservationRepository>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<MenuItemRepository>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Handle circular references in JSON serialization
builder.Services.ConfigureHttpJsonOptions(opt =>
    opt.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

var validationParameters = new TokenValidationParameters
{
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("jwt_super_ultra_secure_secret_key")),
    ValidateIssuer = true,
    ValidateAudience = false,
    ValidateLifetime = true,
    ValidIssuer = builder.Configuration["Jwt:Issuer"]
};
builder.Services.AddSingleton(validationParameters);
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = validationParameters;
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Authenticated", policy => policy.RequireAuthenticatedUser());
});

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly, includeInternalTypes: true);

#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var apiGroup = app.MapGroup("api/");
apiGroup.RequireAuthorization();

#region Reservations CRUD
apiGroup.MapGet("reservations", async ([FromServices] ReservationRepository repository, int? page, int? pageSize) =>
{
    return Results.Ok(await repository.GetAllPaginated(page ?? 1, pageSize ?? 10));
});
apiGroup.MapGet("reservations/{id}", async ([FromServices] ReservationRepository repository, int id) =>
{
    return Results.Ok(await repository.GetById(id));
});
apiGroup.MapPost("reservations", async ([FromServices] ReservationRepository repository, ReservationDto reservationDto,
    IValidator<ReservationDto> validator) =>
{
    var validationResult = validator.Validate(reservationDto);
    if (!validationResult.IsValid)
    {
        return Results.Problem(new HttpValidationProblemDetails(validationResult.ToDictionary()));
    }

    var reservationResult = await repository.Create(
        reservationDto.CustomerId,
        reservationDto.TableId,
        reservationDto.ReservationDate,
        reservationDto.PartySize
    );
    if (reservationResult.IsFailure)
    {
        return Results.NotFound(CreateProblemDetails(reservationResult.Error, 404));
    }
    var reservation = reservationResult.Value;
    int newId = reservation.ReservationId;
    reservationDto.ReservationId = newId;
    return Results.Created($"reservations/{newId}", reservationDto);
});
apiGroup.MapPut("reservations/{id}", async ([FromServices] ReservationRepository repository, ReservationDto reservationDto,
    int id, IValidator<ReservationDto> validator) =>
{
    var validationResult = validator.Validate(reservationDto);
    if (!validationResult.IsValid)
    {
        return Results.Problem(new HttpValidationProblemDetails(validationResult.ToDictionary()));
    }

    var reservationResult = await repository.Update(
        id,
        reservationDto.CustomerId,
        reservationDto.TableId,
        reservationDto.ReservationDate,
        reservationDto.PartySize
    );
    if (reservationResult.IsFailure)
    {
        return Results.NotFound(CreateProblemDetails(reservationResult.Error, 404));
    }
    return Results.Ok(ReservationDto.FromModel(reservationResult.Value));
});
apiGroup.MapDelete("reservations/{id}", async ([FromServices] ReservationRepository repository, int id) =>
{
    return Results.Ok(await repository.Delete(id));
});
#endregion

#region Queries
apiGroup.MapGet("/employees/managers", async ([FromServices] EmployeeRepository repository) =>
{
    return Results.Ok(await repository.ListManagers());
});

apiGroup.MapGet("/reservations/customer/{customerId}", async ([FromServices] ReservationRepository repository, int customerId) =>
{
    return Results.Ok(await repository.GetReservationsByCustomer(customerId));
});

apiGroup.MapGet("/reservations/{reservationId}/orders", async ([FromServices] ReservationRepository repository, int reservationId) =>
{
    var result = await repository.ListOrdersAndMenuItemsv2(reservationId);
    return Results.Ok(result);
});

apiGroup.MapGet("/reservations/{reservationId}/menu-items", async ([FromServices] MenuItemRepository repository, int reservationId) =>
{
    return Results.Ok(await repository.ListOrderedMenuItems(reservationId));
});

apiGroup.MapGet("/employees/{employeeId}/average-order-amount", async ([FromServices] EmployeeRepository repository, int employeeId) =>
{
    return Results.Ok(await repository.CalculateAverageOrderAmount(employeeId));
});

#endregion

app.MapPost("/login", ([FromServices] IJwtTokenGenerator jwtTokenGenerator, UserDto user, IValidator<UserDto> validator) =>
{
    var validationResult = validator.Validate(user);
    if (!validationResult.IsValid)
    {
        return Results.Problem(new HttpValidationProblemDetails(validationResult.ToDictionary()));
    }

    // imagine that I created a user schema in DB with roles and stuff
    if (user.Username != "admin" || user.Password != "Admin_123")
        return Results.Unauthorized();
    var token = jwtTokenGenerator.GenerateToken(user.Username, user.Password);
    return Results.Ok(new { accessToken = token });
})
.WithName("Login");

app.Run();

static ProblemDetails CreateProblemDetails(Error error, int statusCode) =>
new()
{
    Status = statusCode,
    Title = error.Code,
    Detail = error.Description,
    Type = $"https://httpstatuses.com/{statusCode}"
};

