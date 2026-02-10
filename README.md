# Restaurant-Reservation-Manager-EF-Core

A .NET console application demonstrating **Entity Framework Core** with migrations, seeding, repositories, async LINQ queries, views, functions, and stored procedures.

## Tech Stack

* .NET 10.0
* EF Core 10.0
* MSSQL Server
* Git & GitHub

## Projects

* **RestaurantReservation** — Console app (demo & testing)
* **RestaurantReservation.Db** — Data access layer (DbContext, entities, migrations, repositories)

## Setup

1. build the solution
2. create a file appsettings.json in the project base folder with the connection string to your SQL Server instance, e.g.:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RestaurantReservationDb;Trusted_Connection=True;"
  }
}
```
3. create the database and apply migrations:

```bash
cd RestaurantReservation.Db
dotnet ef database update
```
4. run the console app:

```bash
cd RestaurantReservation
dotnet run
```

## Features

* Fully modeled entities with keys, relationships, constraints, and navigations
* Async CRUD operations for all entities
* Repository pattern (`Repositories/{EntityName}Repository.cs`)
* LINQ async queries:

  * List managers
  * Reservations by customer
  * Orders & menu items by reservation
  * Ordered menu items by reservation
  * Average order amount per employee
* Database views queried via EF Core
* Database function: restaurant total revenue
* Stored procedure: customers with large party reservations

