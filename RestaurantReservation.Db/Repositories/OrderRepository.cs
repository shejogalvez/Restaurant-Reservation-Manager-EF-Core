using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class OrderRepository
{
    private readonly RestaurantReservationCoreContext _context;

    public OrderRepository(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<Order> Create(int employeeId, decimal totalAmount, int? reservationId = null)
    {
        var order = new Order
        {
            EmployeeId = employeeId,
            ReservationId = reservationId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = totalAmount
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    // Update
    public async Task<Order?> Update(int orderId, decimal totalAmount)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null) return null;

        order.TotalAmount = totalAmount;

        await _context.SaveChangesAsync();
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
