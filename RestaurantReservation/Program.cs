// See https://aka.ms/new-console-template for more information
using System;
using System.Threading.Tasks;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Services;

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
	}

}


