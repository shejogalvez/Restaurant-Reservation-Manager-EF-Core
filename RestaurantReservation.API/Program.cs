using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using NSwag;
using NSwag.Generation.Processors.Security;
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
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(options => {
    options.DocumentName = "v1";
    options.PostProcess = document =>
    {
        document.Info = new OpenApiInfo
        {
            Version = "v1",
            Title = "Restaurant Reservation API",
            Description = "An ASP.NET Core Web API for managing Restaurant Reservations",
            License = new OpenApiLicense
            {
                Name = "MIT License",
                Url = "https://mit-license.org"
            }
        };
    };
    options.DocumentProcessors.Add(new SecurityDefinitionAppender("JWT Token",
        new OpenApiSecurityScheme {
            Type = OpenApiSecuritySchemeType.ApiKey,
            Name = "Authorization",
            Description = "Copy 'Bearer ' + valid JWT token into field",
            In = OpenApiSecurityApiKeyLocation.Header
        }
    ));
});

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
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

var apiGroup = app.MapGroup("api/");
apiGroup.RequireAuthorization();

#region Reservations CRUD
apiGroup.MapGet("reservations",
[ProducesResponseType<PaginatedResult<Reservation>>(200, Description = "List of reservation of size {pageSize}")]
async ([FromServices] ReservationRepository repository, int page=1, int pageSize=10) =>
{
    var result = await repository.GetAllPaginated(page, pageSize);
    return TypedResults.Ok(new PaginatedResult<ReservationDto> { Count = result.Count, Result = [.. result.Result.Select(r => ReservationDto.FromModel(r))] });
});
apiGroup.MapGet("reservations/{id}", async Task<Results<Ok<ReservationDto>, NotFound<ProblemDetails>>> 
    ([FromServices] ReservationRepository repository, int id) =>
{
    var result = await repository.GetById(id);
    if (result is null) 
    {
        return TypedResults.NotFound(CreateProblemDetails(new Error("Reservation.ReservationId", "The provided Reservationid doesn't exist"), 404));
    }
    return TypedResults.Ok(ReservationDto.FromModel(result));
});
apiGroup.MapPost("reservations", 
    async Task<Results<Created<ReservationDto>, NotFound<ProblemDetails>, InternalServerError<ProblemDetails>, ValidationProblem>>
    ([FromServices] ReservationRepository repository, ReservationDto reservationDto, IValidator<ReservationDto> validator) =>
{
    var validationResult = validator.Validate(reservationDto);
    if (!validationResult.IsValid)
    {
        return TypedResults.ValidationProblem(validationResult.ToDictionary());
    }

    var reservationResult = await repository.Create(
        reservationDto.CustomerId,
        reservationDto.TableId,
        reservationDto.ReservationDate,
        reservationDto.PartySize
    );
    if (reservationResult.IsFailure)
    {
        return reservationResult.Error switch
        {
            NotFoundError e => TypedResults.NotFound(CreateProblemDetails(e, 404)),
            Error e => TypedResults.InternalServerError(CreateProblemDetails(e, 500)),
        };
    }
    var reservation = reservationResult.Value;
    int newId = reservation.ReservationId;
    reservationDto.ReservationId = newId;
    return TypedResults.Created($"reservations/{newId}", reservationDto);
});
apiGroup.MapPut("reservations/{id}", 
    async Task<Results<Ok<ReservationDto>, NotFound<ProblemDetails>, InternalServerError<ProblemDetails>, ValidationProblem>>
    ([FromServices] ReservationRepository repository, ReservationDto reservationDto, int id, IValidator<ReservationDto> validator) =>
{
    var validationResult = validator.Validate(reservationDto);
    if (!validationResult.IsValid)
    {
        return TypedResults.ValidationProblem(validationResult.ToDictionary());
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
        return reservationResult.Error switch
        {
            NotFoundError e => TypedResults.NotFound(CreateProblemDetails(e, 404)),
            Error e => TypedResults.InternalServerError(CreateProblemDetails(e, 500)),
        };
    }
    return TypedResults.Ok(ReservationDto.FromModel(reservationResult.Value));
});
apiGroup.MapDelete("reservations/{id}", async ([FromServices] ReservationRepository repository, int id) =>
{
    return TypedResults.Ok(await repository.Delete(id));
});
#endregion

#region Queries
apiGroup.MapGet("/employees/managers", async ([FromServices] EmployeeRepository repository) =>
{
    var result = await repository.ListManagers();
    return TypedResults.Ok(result.Select(e => EmployeeDto.FromModel(e)));
});

apiGroup.MapGet("/reservations/customer/{customerId}", async ([FromServices] ReservationRepository repository, int customerId) =>
{
    var result = await repository.GetReservationsByCustomer(customerId);
    return TypedResults.Ok(result.Select(e => ReservationDto.FromModel(e)));
});

apiGroup.MapGet("/reservations/{reservationId}/orders", async ([FromServices] ReservationRepository repository, int reservationId) =>
{
    var result = await repository.ListOrdersAndMenuItemsv2(reservationId);
    return TypedResults.Ok(result);
});

apiGroup.MapGet("/reservations/{reservationId}/menu-items", async ([FromServices] MenuItemRepository repository, int reservationId) =>
{
    var result = await repository.ListOrderedMenuItems(reservationId);
    return TypedResults.Ok(result.Select(i => MenuItemDto.FromModel(i)));
});

apiGroup.MapGet("/employees/{employeeId}/average-order-amount", async Task<Results<Ok<decimal>, NotFound<ProblemDetails>>>
    ([FromServices] EmployeeRepository repository, int employeeId) =>
{
    var result = await repository.CalculateAverageOrderAmount(employeeId);
    if (result.IsFailure)
    {
        return TypedResults.NotFound(CreateProblemDetails(result.Error, 404));
    }
    return TypedResults.Ok(result.Value);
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

