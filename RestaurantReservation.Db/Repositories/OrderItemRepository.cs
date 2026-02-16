using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class OrderItemRepository
{
    private readonly RestaurantReservationCoreContext _context;

    public OrderItemRepository(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<OrderItem> Create(int orderId, int itemId, int quantity)
    {
        var orderItem = new OrderItem
        {
            OrderId = orderId,
            ItemId = itemId,
            Quantity = quantity
        };

        _context.OrderItems.Add(orderItem);
        await _context.SaveChangesAsync();
        return orderItem;
    }

    // Update
    public async Task<OrderItem?> Update(int orderItemId, int quantity)
    {
        var orderItem = await _context.OrderItems.FindAsync(orderItemId);
        if (orderItem == null) return null;

        orderItem.Quantity = quantity;

        await _context.SaveChangesAsync();
        return orderItem;
    }

    // Delete
    public async Task<bool> Delete(int orderItemId)
    {
        var orderItem = await _context.OrderItems.FindAsync(orderItemId);
        if (orderItem == null) return false;

        _context.OrderItems.Remove(orderItem);
        await _context.SaveChangesAsync();
        return true;
    }

    // Read
    public async Task<OrderItem?> GetById(int orderItemId)
    {
        return await _context.OrderItems.FindAsync(orderItemId);
    }

    public async Task<PaginatedResult<OrderItem>> GetAllPaginated(int pageNumber, int pageSize)
    {
        var totalCount = await _context.OrderItems.CountAsync();
        var items = await _context.OrderItems
            .OrderBy(c => c.OrderItemId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return new PaginatedResult<OrderItem> { Count = totalCount, Result = items.AsReadOnly() };
    }
}
