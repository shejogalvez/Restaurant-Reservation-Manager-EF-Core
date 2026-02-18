using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Utils;

namespace RestaurantReservation.Db.Repositories;

public class OrderItemRepository
{
    private readonly RestaurantReservationCoreContext _context;

    public OrderItemRepository(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<Result<OrderItem>> Create(int orderId, int itemId, int quantity)
    {
        var order = await _context.Orders.Include(x => x.Reservation).Where(x => x.OrderId == orderId).FirstOrDefaultAsync();
        if (order == null) return new NotFoundError("OrderItem.OrderId", "The provided OrderId doesn't exist");
        var item = await _context.MenuItems.FindAsync(itemId);
        if (item == null) return new NotFoundError("OrderItem.ItemId", "The provided ItemId doesn't exist");
        if (order.Reservation.RestaurantId != item.RestaurantId) 
        {
            return new ConflictError("OrderItem.RestaurantId", "Cannot order from a restaurant an item not from that restaurant");
        }
        var orderItem = new OrderItem
        {
            OrderId = orderId,
            ItemId = itemId,
            Quantity = quantity
        };

        _context.OrderItems.Add(orderItem);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return orderItem;
    }

    // Update
    public async Task<Result<OrderItem>> Update(int orderItemId, int quantity)
    {
        var orderItem = await _context.OrderItems.FindAsync(orderItemId);
        if (orderItem == null) return new NotFoundError("OrderItem.OrderItemId", "The provided OrderItemId doesn't exist");

        orderItem.Quantity = quantity;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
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
