// See https://aka.ms/new-console-template for more information
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Repositories;

class Program
{
	static async Task Main()
	{
		Console.WriteLine("Service demo starting...");

		using var context = new RestaurantReservationCoreContext();

		var restaurantService = new RestaurantService(context);
		var tableService = new TableService(context);
		var employeeService = new EmployeeService(context);
		var menuItemService = new MenuItemService(context);
		var customerService = new CustomerService(context);
		var reservationService = new ReservationService(context);
		var orderService = new OrderService(context);
		var orderItemService = new OrderItemService(context);

        #region Create
		// Create
		var restaurant = await restaurantService.Create("Demo Resto", "123 Demo St", "555-0100", "9am-9pm");
		Console.WriteLine($"Created Restaurant {restaurant.RestaurantId}: {restaurant.Name}");

		var table = await tableService.Create(restaurant.RestaurantId, 4);
		Console.WriteLine($"Created Table {table.TableId} (capacity {table.Capacity})");

		var employee = await employeeService.Create(restaurant.RestaurantId, "Alice", "Smith", "Server");
		Console.WriteLine($"Created Employee {employee.EmployeeId}: {employee.FirstName} {employee.LastName}");

		var menuItem = await menuItemService.Create(restaurant.RestaurantId, "Burger", 9.99m, "Tasty burger");
		Console.WriteLine($"Created MenuItem {menuItem.ItemId}: {menuItem.Name} ${menuItem.Price}");

		var customer = await customerService.Create("John", "Doe", "john@example.com", "555-0200");
		Console.WriteLine($"Created Customer {customer.CustomerId}: {customer.FirstName} {customer.LastName}");

		var reservationDate = DateTime.UtcNow.AddDays(1);
		var reservation = await reservationService.Create(customer.CustomerId, restaurant.RestaurantId, table.TableId, reservationDate, 2);
		Console.WriteLine($"Created Reservation {reservation.ReservationId} on {reservation.ReservationDate}");

		var order = await orderService.Create(employee.EmployeeId, 19.98m, reservation.ReservationId);
		Console.WriteLine($"Created Order {order.OrderId} (Total {order.TotalAmount})");

		var orderItem = await orderItemService.Create(order.OrderId, menuItem.ItemId, 2);
		Console.WriteLine($"Created OrderItem {orderItem.OrderItemId} (Qty {orderItem.Quantity})");
        #endregion

        #region Update
		// Update
		await restaurantService.Update(restaurant.RestaurantId, "Demo Resto Updated", restaurant.Address, restaurant.PhoneNumber, restaurant.OpeningHours);
		Console.WriteLine($"Updated Restaurant Name: {restaurant.Name}");

		await tableService.Update(table.TableId, 6);
		Console.WriteLine($"Updated Table Capacity: {table.Capacity}");

		await customerService.Update(customer.CustomerId, customer.FirstName, customer.LastName, customer.Email, "555-0300");
		Console.WriteLine($"Updated Customer Phone: {customer.PhoneNumber}");

		await menuItemService.Update(menuItem.ItemId, menuItem.Name, 11.50m, menuItem.Description);
		Console.WriteLine($"Updated MenuItem Price: {menuItem.Price}");

		await orderService.Update(order.OrderId, 23.00m);
		Console.WriteLine($"Updated Order Total: {order.TotalAmount}");

		await reservationService.Update(reservation.ReservationId, reservation.TableId, reservation.ReservationDate, 3);
		Console.WriteLine($"Updated Reservation PartySize: {reservation.PartySize}");

		await employeeService.Update(employee.EmployeeId, employee.FirstName, employee.LastName, "Head Server");
		Console.WriteLine($"Updated Employee Position: {employee.Position}");

		await orderItemService.Update(orderItem.OrderItemId, 3);
		Console.WriteLine($"Updated OrderItem Qty: {orderItem.Quantity}");
        #endregion

        #region Delete
		// Delete (child -> parent order)
		var deletedOrderItem = await orderItemService.Delete(orderItem.OrderItemId);
		Console.WriteLine($"Deleted OrderItem: {deletedOrderItem}");

		var deletedOrder = await orderService.Delete(order.OrderId);
		Console.WriteLine($"Deleted Order: {deletedOrder}");

		var deletedReservation = await reservationService.Delete(reservation.ReservationId);
		Console.WriteLine($"Deleted Reservation: {deletedReservation}");

		var deletedCustomer = await customerService.Delete(customer.CustomerId);
		Console.WriteLine($"Deleted Customer: {deletedCustomer}");

		var deletedMenuItem = await menuItemService.Delete(menuItem.ItemId);
		Console.WriteLine($"Deleted MenuItem: {deletedMenuItem}");

		var deletedEmployee = await employeeService.Delete(employee.EmployeeId);
		Console.WriteLine($"Deleted Employee: {deletedEmployee}");

		var deletedTable = await tableService.Delete(table.TableId);
		Console.WriteLine($"Deleted Table: {deletedTable}");

		var deletedRestaurant = await restaurantService.Delete(restaurant.RestaurantId);
		Console.WriteLine($"Deleted Restaurant: {deletedRestaurant}");

		Console.WriteLine("Service demo complete.");
        #endregion

        #region Queries
        // Read / Queries

        var managers = await employeeService.ListManagers();
		IEnumerable<string> a = managers.Select(m => $"- {m.FirstName} {m.LastName}");
        var formattedManagers = string.Join('\n', a);
        Console.WriteLine($"Manager Employees:\n{formattedManagers}");

        var reservations = await reservationService.GetReservationsByCustomer(5);
        var formattedReservations = string.Join('\n', reservations.Select(m => $"- {m.ReservationId} on {m.ReservationDate}"));
        Console.WriteLine($"Customer 15 reservations: \n{formattedReservations}");

        var ordersAndMenus = await reservationService.ListOrdersAndMenuItems(25);
        var formattedOrdersAndMenus = string.Join('\n', ordersAndMenus.Select(o => $"""
        - Order {o.OrderId} Had the menuitems:
        {string.Join("  \n", o.OrderItems.Select(oi => $"> {oi.Item.Name}: ${oi.Item.Price}; quantity: {oi.Quantity}"))}
        """));
        Console.WriteLine($"orders and menus for Reservation 25: \n{formattedOrdersAndMenus}");

        var orderedMenuitems = await menuItemService.ListOrderedMenuItems(5);
        var formattedOrderedMenuitems = string.Join('\n', orderedMenuitems.Select(m => $"- item {m.ItemId}: {m.Name} {m.Price}"));
        Console.WriteLine($"Customer 5 reservations: \n{formattedOrderedMenuitems}");

        var averageOrderAmount = await employeeService.CalculateAverageOrderAmount(1);
        Console.WriteLine($"Average order amount for employee 1 is: ${averageOrderAmount}");
        #endregion

		var ReservationsView = await reservationService.ShowReservationsWithRestaurantsAndCustomers();
		Console.WriteLine("Results from reservations View:");
		await foreach (var r in ReservationsView)
		{
			Console.WriteLine($"Reservation {r.ReservationId}: Restaurant {r.RestaurantId}, Customer {r.CustomerId}");
		}
		Console.WriteLine($"{await ReservationsView.CountAsync()} results found");

		var EmployeesView = await employeeService.ShowEmployeesWithRestaurant();
		Console.WriteLine("Results from Employees View:");
		await foreach (var r in EmployeesView)
		{
			Console.WriteLine($"Employee {r.EmployeeId}: Restaurant {r.RestaurantId}");
		}
		Console.WriteLine($"{await EmployeesView.CountAsync()} results found");

		// Function call
		Console.WriteLine($"Restaurant 1 revenue: {restaurantService.CalculateRestaurantRevenue(1)}");

		// context method can be translated to db function
		var q = context.Restaurants
		.Where(r => context.CalculateRestaurantRevenue(r.RestaurantId) > 400)
		.Select(r => new {
            r.RestaurantId, 
			TotalRevenue = context.CalculateRestaurantRevenue(r.RestaurantId)
		})
		.AsAsyncEnumerable();
		Console.WriteLine("Restaurants with more revenue than 400:");
		await foreach (var r in q)
		{
			Console.WriteLine($"Restaurant {r.RestaurantId}, total revenue: {r.TotalRevenue}");
		}
		Console.WriteLine($"{await EmployeesView.CountAsync()} results found");

        var customers = await customerService.GetCustomersWithPartiesGreaterThan(5);
        var formattedCustomers = string.Join(
			'\n', 
			customers.Select(c => $"{c.CustomerId}: {c.FirstName} {c.LastName}")
		);
        Console.WriteLine($"customers who have made reservations with a party size greater than 5:\n{formattedCustomers}");
	}

}


