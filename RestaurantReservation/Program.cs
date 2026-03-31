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
		Console.WriteLine("Repository demo starting...");

		using var context = new RestaurantReservationCoreContext();

		var restaurantRepository = new RestaurantRepository(context);
		var tableRepository = new TableRepository(context);
		var employeeRepository = new EmployeeRepository(context);
		var menuItemRepository = new MenuItemRepository(context);
		var customerRepository = new CustomerRepository(context);
		var reservationRepository = new ReservationRepository(context);
		var orderRepository = new OrderRepository(context);
		var orderItemRepository = new OrderItemRepository(context);

        #region Create
		// Create
		var restaurant = (await restaurantRepository.Create("Demo Resto", "123 Demo St", "555-0100", "9am-9pm")).Value;
		Console.WriteLine($"Created Restaurant {restaurant.RestaurantId}: {restaurant.Name}");

		var table = (await tableRepository.Create(restaurant.RestaurantId, 4)).Value;
		Console.WriteLine($"Created Table {table.TableId} (capacity {table.Capacity})");

		var employee = (await employeeRepository.Create(restaurant.RestaurantId, "Alice", "Smith", "Server")).Value;
		Console.WriteLine($"Created Employee {employee.EmployeeId}: {employee.FirstName} {employee.LastName}");

		var menuItem = (await menuItemRepository.Create(restaurant.RestaurantId, "Burger", 9.99m, "Tasty burger")).Value;
		Console.WriteLine($"Created MenuItem {menuItem.ItemId}: {menuItem.Name} ${menuItem.Price}");

		var customer = (await customerRepository.Create("John", "Doe", "john@example.com", "555-0200")).Value;
		Console.WriteLine($"Created Customer {customer.CustomerId}: {customer.FirstName} {customer.LastName}");

		var reservationDate = DateTime.UtcNow.AddDays(1);
		var reservation = (await reservationRepository.Create(customer.CustomerId, table.TableId, reservationDate, 2)).Value;
		Console.WriteLine($"Created Reservation {reservation.ReservationId} on {reservation.ReservationDate}");

		var order = (await orderRepository.Create(employee.EmployeeId, 19.98m, reservation.ReservationId)).Value;
		Console.WriteLine($"Created Order {order.OrderId} (Total {order.TotalAmount})");

		var orderItem = (await orderItemRepository.Create(order.OrderId, menuItem.ItemId, 2)).Value;
		Console.WriteLine($"Created OrderItem {orderItem.OrderItemId} (Qty {orderItem.Quantity})");
        #endregion

        #region Update
		// Update
		await restaurantRepository.Update(restaurant.RestaurantId, "Demo Resto Updated", restaurant.Address, restaurant.PhoneNumber, restaurant.OpeningHours);
		Console.WriteLine($"Updated Restaurant Name: {restaurant.Name}");

		await tableRepository.Update(table.TableId, 6);
		Console.WriteLine($"Updated Table Capacity: {table.Capacity}");

		await customerRepository.Update(customer.CustomerId, customer.FirstName, customer.LastName, customer.Email, "555-0300");
		Console.WriteLine($"Updated Customer Phone: {customer.PhoneNumber}");

		await menuItemRepository.Update(menuItem.ItemId, menuItem.Name, 11.50m, menuItem.Description);
		Console.WriteLine($"Updated MenuItem Price: {menuItem.Price}");

		await orderRepository.Update(order.OrderId, 23.00m);
		Console.WriteLine($"Updated Order Total: {order.TotalAmount}");

		await reservationRepository.Update(reservation.ReservationId, reservation.TableId, customer.CustomerId, reservation.ReservationDate, 3);
		Console.WriteLine($"Updated Reservation PartySize: {reservation.PartySize}");

		await employeeRepository.Update(employee.EmployeeId, employee.FirstName, employee.LastName, "Head Server");
		Console.WriteLine($"Updated Employee Position: {employee.Position}");

		await orderItemRepository.Update(orderItem.OrderItemId, 3);
		Console.WriteLine($"Updated OrderItem Qty: {orderItem.Quantity}");
        #endregion

        #region Delete
		// Delete (child -> parent order)
		var deletedOrderItem = await orderItemRepository.Delete(orderItem.OrderItemId);
		Console.WriteLine($"Deleted OrderItem: {deletedOrderItem}");

		var deletedOrder = await orderRepository.Delete(order.OrderId);
		Console.WriteLine($"Deleted Order: {deletedOrder}");

		var deletedReservation = await reservationRepository.Delete(reservation.ReservationId);
		Console.WriteLine($"Deleted Reservation: {deletedReservation}");

		var deletedCustomer = await customerRepository.Delete(customer.CustomerId);
		Console.WriteLine($"Deleted Customer: {deletedCustomer}");

		var deletedMenuItem = await menuItemRepository.Delete(menuItem.ItemId);
		Console.WriteLine($"Deleted MenuItem: {deletedMenuItem}");

		var deletedEmployee = await employeeRepository.Delete(employee.EmployeeId);
		Console.WriteLine($"Deleted Employee: {deletedEmployee}");

		var deletedTable = await tableRepository.Delete(table.TableId);
		Console.WriteLine($"Deleted Table: {deletedTable}");

		var deletedRestaurant = await restaurantRepository.Delete(restaurant.RestaurantId);
		Console.WriteLine($"Deleted Restaurant: {deletedRestaurant}");

		Console.WriteLine("Repository demo complete.");
        #endregion

        #region Queries
        // Read / Queries

        var managers = await employeeRepository.ListManagers();
		IEnumerable<string> a = managers.Select(m => $"- {m.FirstName} {m.LastName}");
        var formattedManagers = string.Join('\n', a);
        Console.WriteLine($"Manager Employees:\n{formattedManagers}");

        var reservations = await reservationRepository.GetReservationsByCustomer(5);
        var formattedReservations = string.Join('\n', reservations.Select(m => $"- {m.ReservationId} on {m.ReservationDate}"));
        Console.WriteLine($"Customer 15 reservations: \n{formattedReservations}");

        var ordersAndMenus = await reservationRepository.ListOrdersAndMenuItems(25);
        var formattedOrdersAndMenus = string.Join('\n', ordersAndMenus.Select(o => $"""
        - Order {o.OrderId} Had the menuitems:
        {string.Join("  \n", o.OrderItems.Select(oi => $"> {oi.Item.Name}: ${oi.Item.Price}; quantity: {oi.Quantity}"))}
        """));
        Console.WriteLine($"orders and menus for Reservation 25: \n{formattedOrdersAndMenus}");

        var orderedMenuitems = await menuItemRepository.ListOrderedMenuItems(5);
        var formattedOrderedMenuitems = string.Join('\n', orderedMenuitems.Select(m => $"- item {m.ItemId}: {m.Name} {m.Price}"));
        Console.WriteLine($"Customer 5 reservations: \n{formattedOrderedMenuitems}");

        var averageOrderAmount = await employeeRepository.CalculateAverageOrderAmount(1);
        Console.WriteLine($"Average order amount for employee 1 is: ${averageOrderAmount.Value}");
        #endregion

		var ReservationsView = await reservationRepository.ShowReservationsWithRestaurantsAndCustomers();
		Console.WriteLine("Results from reservations View:");
		await foreach (var r in ReservationsView)
		{
			Console.WriteLine($"Reservation {r.ReservationId}: Restaurant {r.RestaurantId}, Customer {r.CustomerId}");
		}
		Console.WriteLine($"{await ReservationsView.CountAsync()} results found");

		var EmployeesView = await employeeRepository.ShowEmployeesWithRestaurant();
		Console.WriteLine("Results from Employees View:");
		await foreach (var r in EmployeesView)
		{
			Console.WriteLine($"Employee {r.EmployeeId}: Restaurant {r.RestaurantId}");
		}
		Console.WriteLine($"{await EmployeesView.CountAsync()} results found");

		// Function call
		Console.WriteLine($"Restaurant 1 revenue: {restaurantRepository.CalculateRestaurantRevenue(1)}");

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

        var customers = await customerRepository.GetCustomersWithPartiesGreaterThan(5);
        var formattedCustomers = string.Join(
			'\n', 
			customers.Select(c => $"{c.CustomerId}: {c.FirstName} {c.LastName}")
		);
        Console.WriteLine($"customers who have made reservations with a party size greater than 5:\n{formattedCustomers}");
	}

}


