using Microsoft.AspNetCore.Mvc;
using RestaurantReservation.API.dto;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<RestaurantReservationCoreContext>();
builder.Services.AddScoped<ReservationRepository>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapGet("/reservations", async ([FromServices] ReservationRepository repository, int? page, int? pageSize) =>
{ 
    return Results.Ok(await repository.GetAllPaginated(page ?? 1, pageSize ?? 10));
});
app.MapGet("/reservations/{id}", async ([FromServices] ReservationRepository repository, int id) =>
{ 
    return Results.Ok(await repository.GetById(id));
});
app.MapPost("/reservations", async ([FromServices] ReservationRepository repository, ReservationDto reservationDto) =>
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
    return Results.Created($"/reservations/{newId}", reservationDto);
});
app.MapPut("/reservations", async ([FromServices] ReservationRepository repository, ReservationDto reservationDto) =>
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
app.MapDelete("/reservations/{id}", async ([FromServices] ReservationRepository repository, int id) =>
{ 
    return Results.Ok(await repository.Delete(id));
});

app.Run();
