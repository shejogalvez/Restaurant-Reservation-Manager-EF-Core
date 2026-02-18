using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Utils;

namespace RestaurantReservation.Db.Repositories;

public class MenuItemRepository
{
    private readonly RestaurantReservationCoreContext _context;

    public MenuItemRepository(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<Result<MenuItem>> Create(int restaurantId, string name, decimal price, string? description = null)
    {
        var restaurant = await _context.Restaurants.FindAsync(restaurantId);
        if (restaurant == null) return new NotFoundError("Restaurant.RestaurantId", "The provided RestaurantId doesn't exist");
        var menuItem = new MenuItem
        {
            RestaurantId = restaurantId,
            Name = name,
            Price = price,
            Description = description
        };

        _context.MenuItems.Add(menuItem);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return menuItem;
    }

    // Update
    public async Task<Result<MenuItem>> Update(int itemId, string name, decimal price, string? description = null)
    {
        var menuItem = await _context.MenuItems.FindAsync(itemId);
        if (menuItem == null) return new NotFoundError("MenuItem.ItemId", "The provided ItemId doesn't exist");

        menuItem.Name = name;
        menuItem.Price = price;
        menuItem.Description = description;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return menuItem;
    }

    // Delete
    public async Task<bool> Delete(int itemId)
    {
        var menuItem = await _context.MenuItems.FindAsync(itemId);
        if (menuItem == null) return false;

        _context.MenuItems.Remove(menuItem);
        await _context.SaveChangesAsync();
        return true;
    }

    // Read
    public async Task<MenuItem?> GetById(int itemId)
    {
        return await _context.MenuItems.FindAsync(itemId);
    }

    public async Task<PaginatedResult<MenuItem>> GetAllPaginated(int pageNumber, int pageSize)
    {
        var totalCount = await _context.MenuItems.CountAsync();
        var items = await _context.MenuItems
            .OrderBy(c => c.ItemId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return new PaginatedResult<MenuItem> { Count = totalCount, Result = items.AsReadOnly() };
    }

    // Queries
    /// <summary>
    /// This method takes a reservation identifier as a parameter and finds the menu items ordered 
    /// in that specific reservation. 
    /// </summary>
    /// <param name="ReservationId">Reservation identifier.</param>
    public async Task<IReadOnlyCollection<MenuItem>> ListOrderedMenuItems(int ReservationId)
    {
        return [.. _context.MenuItems.Where(
            mi => mi.OrderItems.Any(oi => oi.Order.ReservationId == ReservationId)
        )];
    }
}
