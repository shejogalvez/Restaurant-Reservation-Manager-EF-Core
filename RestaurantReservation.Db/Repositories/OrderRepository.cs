using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Utils;

namespace RestaurantReservation.Db.Repositories;

public class OrderRepository
{
    private readonly RestaurantReservationCoreContext _context;

    public OrderRepository(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<Result<Order>> Create(int employeeId, decimal totalAmount, int reservationId)
    {
        var reservation = await _context.Reservations.FindAsync(reservationId);
        if (reservation == null) return new NotFoundError("Order.ReservationId", "The provided ReservationId doesn't exist");
        var order = new Order
        {
            EmployeeId = employeeId,
            ReservationId = reservationId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = totalAmount
        };

        _context.Orders.Add(order);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return order;
    }

    // Update
    public async Task<Result<Order>> Update(int orderId, decimal totalAmount)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null) return new NotFoundError("Order.OrderId", "The provided OrderId doesn't exist");

        order.TotalAmount = totalAmount;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return order;
    }

    // Delete
    public async Task<bool> Delete(int orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null) return false;

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        return true;
    }

    // Read
    public async Task<Order?> GetById(int orderId)
    {
        return await _context.Orders.FindAsync(orderId);
    }

    public async Task<PaginatedResult<Order>> GetAllPaginated(int pageNumber, int pageSize)
    {
        var totalCount = await _context.Orders.CountAsync();
        var orders = await _context.Orders
            .OrderBy(c => c.OrderId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return new PaginatedResult<Order> { Count = totalCount, Result = orders.AsReadOnly() };
    }
}
