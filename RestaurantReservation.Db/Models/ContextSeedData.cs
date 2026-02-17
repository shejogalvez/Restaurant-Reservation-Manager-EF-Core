using System;
using Microsoft.EntityFrameworkCore;

namespace RestaurantReservation.Db.Models;
public partial class RestaurantReservationCoreContext : DbContext
{
    partial void OnModelCreatingSeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurant>(b =>
        {
            b.Property(x => x.Name).IsRequired();
            b.HasData(
                new Restaurant { RestaurantId = 1, Name = "The Copper Fork", Address = "123 Main St, Springfield", PhoneNumber = "(555) 123-4567", OpeningHours = "11:00-22:00" },
                new Restaurant { RestaurantId = 2, Name = "Olive & Oak", Address = "78 Oak Avenue, Riverdale", PhoneNumber = "(555) 987-6543", OpeningHours = "10:00-21:00" },
                new Restaurant { RestaurantId = 3, Name = "Blue Harbor Bistro", Address = "402 Harbor Rd, Bayview", PhoneNumber = "(555) 555-0101", OpeningHours = "12:00-23:00" },
                new Restaurant { RestaurantId = 4, Name = "Saffron Table", Address = "9 Spice Lane, Oldtown", PhoneNumber = "(555) 222-3344", OpeningHours = "17:00-23:00" },
                new Restaurant { RestaurantId = 5, Name = "Green Garden Café", Address = "210 Greenway Blvd, Midtown", PhoneNumber = "(555) 444-7788", OpeningHours = "08:00-16:00" }
            );
        });

        // Customers: 40
        var customers = Enumerable.Range(1, 40).Select(i => new Customer
        {
            CustomerId = i,
            FirstName = new[] { "Emma", "Liam", "Olivia", "Noah", "Ava", "Elijah", "Sophia", "Logan", "Isabella", "Lucas" }[(i - 1) % 10],
            LastName = $"Customer{i}",
            Email = $"customer{i}@example.com",
            PhoneNumber = $"(555) {1000 + i:0000}"
        }).ToArray();
        modelBuilder.Entity<Customer>().HasData(customers);

        // Tables: 10 (spread across 5 restaurants)
        var tables = Enumerable.Range(1, 10).Select(i => new Table
        {
            TableId = i,
            RestaurantId = ((i - 1) % 5) + 1,
            Capacity = new short[] { 2, 4, 6, 4, 8, 2 }[(i - 1) % 5]
        }).ToArray();
        modelBuilder.Entity<Table>().HasData(tables);

        // Employees: 10
        var employeeFirst = new[] { "Sophia", "Mason", "Isabella", "Ethan", "Mia", "Oliver", "Charlotte", "Benjamin", "Amelia", "James" };
        var employeeLast = new[] { "Reed", "Clark", "Nguyen", "Lopez", "Patel", "Wong", "Kim", "Singh", "Hernandez", "Turner" };
        var PositionsArray = new[] { "Manager", "HeadChef", "SousChef", "VIPOrdersWaiter", "StandardWaiter", "AssistantWaiter" };
        var employees = Enumerable.Range(1, 10).Select(i => new Employee
        {
            EmployeeId = i,
            RestaurantId = ((i - 1) % 5) + 1,
            FirstName = employeeFirst[(i - 1) % employeeFirst.Length],
            LastName = employeeLast[(i - 1) % employeeLast.Length],
            Position = PositionsArray[(i - 1) % PositionsArray.Length]
        }).ToArray();
        modelBuilder.Entity<Employee>().HasData(employees);

        // MenuItems: 100 (distributed across restaurants)
        var adjectives = new[] { "Roasted", "Grilled", "Crispy", "Pan-Seared", "Herb-Crusted", "Smoked", "Glazed", "Charred", "Spiced", "Fresh" };
        var dishes = new[] { "Salmon", "Chicken", "Caesar Salad", "Burger", "Margherita Pizza", "Pasta Carbonara", "Clam Chowder", "Tikka Masala", "Avocado Toast", "Lamb Chops" };
        var menuItems = Enumerable.Range(1, 100).Select(i => new MenuItem
        {
            ItemId = i,
            RestaurantId = ((i - 1) % 5) + 1,
            Name = $"{adjectives[(i - 1) % adjectives.Length]} {dishes[(i - 1) % dishes.Length]}",
            Description = $"{adjectives[(i - 1) % adjectives.Length]} {dishes[(i - 1) % dishes.Length]} with house recipe",
            Price = Math.Round(5m + (i % 20) * 0.75m, 2)
        }).ToArray();
        modelBuilder.Entity<MenuItem>().HasData(menuItems);

        // Reservations: 50
        var startDate = new DateTime(2026, 3, 1, 17, 0, 0);
        var reservations = Enumerable.Range(1, 50).Select(i => {
            var restId = ((i - 1) % 5) + 1;
            var selectableTablesId = tables
                                    .Where(t => t.RestaurantId == restId)
                                    .Select(t => t.TableId)
                                    .ToArray();
            return new Reservation
            {
                ReservationId = i,
                CustomerId = ((i - 1) % 40) + 1,
                RestaurantId = restId,
                TableId = selectableTablesId[i % selectableTablesId.Length],
                ReservationDate = startDate.AddDays((i - 1) / 5).AddHours((i - 1) % 5),
                PartySize = (short)(((i - 1) % 6) + 1)
            };
        }).ToArray();
        modelBuilder.Entity<Reservation>().HasData(reservations);

        // Orders: create 50 orders (one per reservation)
        var orders = Enumerable.Range(1, 50).Select(i => {
            var selectableEmployeesId = employees
                                    .Where(e => e.RestaurantId == reservations[i - 1].RestaurantId)
                                    .Select(e => e.EmployeeId)
                                    .ToArray();
            return new Order
            {
                OrderId = i,
                ReservationId = i,
                EmployeeId = selectableEmployeesId[i % selectableEmployeesId.Length],
                OrderDate = reservations[i - 1].ReservationDate.AddMinutes(15),
                TotalAmount = Math.Round(10m + (i % 5) * 12.5m, 2)
            };
        }).ToArray();
        modelBuilder.Entity<Order>().HasData(orders);

        // OrderItems (menuorders): 150
        var orderItems = Enumerable.Range(1, 150).Select(i => {
            var OrderId = ((i - 1) % 50) + 1;
            var selectableItemsId = menuItems
                                    .Where(mi => mi.RestaurantId == reservations[OrderId - 1].RestaurantId)
                                    .Select(mi => mi.ItemId)
                                    .ToArray();
            return new OrderItem
            {
                OrderItemId = i,
                OrderId = OrderId,
                ItemId = selectableItemsId[i % selectableItemsId.Length],
                Quantity = ((i - 1) % 3) + 1
            };
        }).ToArray();
        modelBuilder.Entity<OrderItem>().HasData(orderItems);
    }
}