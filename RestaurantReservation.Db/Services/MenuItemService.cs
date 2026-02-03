using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Services;

public class MenuItemService
{
    private readonly RestaurantReservationCoreContext _context;

    public MenuItemService(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<MenuItem> Create(int restaurantId, string name, decimal price, string? description = null)
    {
        var menuItem = new MenuItem
        {
            RestaurantId = restaurantId,
            Name = name,
            Price = price,
            Description = description
        };

        _context.MenuItems.Add(menuItem);
        await _context.SaveChangesAsync();
        return menuItem;
    }

    // Update
    public async Task<MenuItem?> Update(int itemId, string name, decimal price, string? description = null)
    {
        var menuItem = await _context.MenuItems.FindAsync(itemId);
        if (menuItem == null) return null;

        menuItem.Name = name;
        menuItem.Price = price;
        menuItem.Description = description;

        await _context.SaveChangesAsync();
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
}
