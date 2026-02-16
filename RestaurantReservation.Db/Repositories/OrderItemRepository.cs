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
}
