using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Utils;

namespace RestaurantReservation.Db.Repositories;

public class RestaurantRepository
{
    private readonly RestaurantReservationCoreContext _context;

    public RestaurantRepository(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<Result<Restaurant>> Create(string name, string address, string? phoneNumber = null, string? openingHours = null)
    {
        var restaurant = new Restaurant
        {
            Name = name,
            Address = address,
            PhoneNumber = phoneNumber,
            OpeningHours = openingHours
        };

        _context.Restaurants.Add(restaurant);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return restaurant;
    }

    // Update
    public async Task<Result<Restaurant>> Update(int restaurantId, string name, string address, string? phoneNumber = null, string? openingHours = null)
    {
        var restaurant = await _context.Restaurants.FindAsync(restaurantId);
        if (restaurant == null) return new NotFoundError("Restaurant.RestaurantId", "The provided RestaurantId doesn't exist");

        restaurant.Name = name;
        restaurant.Address = address;
        restaurant.PhoneNumber = phoneNumber;
        restaurant.OpeningHours = openingHours;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return restaurant;
    }

    // Delete
    public async Task<bool> Delete(int restaurantId)
    {
        var restaurant = await _context.Restaurants.FindAsync(restaurantId);
        if (restaurant == null) return false;

        _context.Restaurants.Remove(restaurant);
        await _context.SaveChangesAsync();
        return true;
    }

    // Read
    public async Task<Restaurant?> GetById(int restaurantId)
    {
        return await _context.Restaurants.FindAsync(restaurantId);
    }

    public async Task<PaginatedResult<Restaurant>> GetAllPaginated(int pageNumber, int pageSize)
    {
        var totalCount = await _context.Restaurants.CountAsync();
        var restaurants = await _context.Restaurants
            .OrderBy(c => c.RestaurantId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return new PaginatedResult<Restaurant> { Count = totalCount, Result = restaurants.AsReadOnly() };
    }

    // Queries
    public decimal CalculateRestaurantRevenue(int RestaurantId)
    {
        return _context.CalculateRestaurantRevenue(RestaurantId);
    }
}
