using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using RestaurantReservation.API.dto;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Repositories;

var builder = WebApplication.CreateBuilder(args);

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


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Reservations CRUD
app.MapGet("api/reservations", async ([FromServices] ReservationRepository repository, int? page, int? pageSize) =>
{ 
    return Results.Ok(await repository.GetAllPaginated(page ?? 1, pageSize ?? 10));
});
app.MapGet("api/reservations/{id}", async ([FromServices] ReservationRepository repository, int id) =>
{ 
    return Results.Ok(await repository.GetById(id));
});
app.MapPost("api/reservations", async ([FromServices] ReservationRepository repository, ReservationDto reservationDto) =>
{ 
    var reservation = await repository.Create(
        reservationDto.CustomerId,
        reservationDto.RestaurantId,
        reservationDto.TableId,
        reservationDto.ReservationDate,
        reservationDto.PartySize
    );
    int newId = reservation.ReservationId;
    reservationDto.ReservationId = newId;
    return Results.Created($"api/reservations/{newId}", reservationDto);
});
app.MapPut("api/reservations", async ([FromServices] ReservationRepository repository, ReservationDto reservationDto) =>
{ 
    var reservation = await repository.Update(
        reservationDto.ReservationId,
        reservationDto.TableId,
        reservationDto.ReservationDate,
        reservationDto.PartySize
    );
    if (reservation is null)
        return Results.NotFound();
    return Results.Ok(ReservationDto.FromModel(reservation));
});
app.MapDelete("api/reservations/{id}", async ([FromServices] ReservationRepository repository, int id) =>
{ 
    return Results.Ok(await repository.Delete(id));
});

//Queries
app.MapGet("/api/employees/managers", async ([FromServices] EmployeeRepository repository) =>
{
    return Results.Ok(await repository.ListManagers());
});

app.MapGet("/api/reservations/customer/{customerId}", async ([FromServices] ReservationRepository repository, int customerId) =>
{
    return Results.Ok(await repository.GetReservationsByCustomer(customerId));
});

app.MapGet("/api/reservations/{reservationId}/orders", async ([FromServices] ReservationRepository repository, int reservationId) =>
{
    var result = await repository.ListOrdersAndMenuItemsv2(reservationId);
    return Results.Ok(result);
});

app.MapGet("/api/reservations/{reservationId}/menu-items", async ([FromServices] MenuItemRepository repository, int reservationId) =>
{
    return Results.Ok(await repository.ListOrderedMenuItems(reservationId));
});

app.MapGet("/api/employees/{employeeId}/average-order-amount", async ([FromServices] EmployeeRepository repository, int employeeId) =>
{
    return Results.Ok(await repository.CalculateAverageOrderAmount(employeeId));
});


app.Run();
