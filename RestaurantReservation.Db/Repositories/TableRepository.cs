using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Utils;

namespace RestaurantReservation.Db.Repositories;

public class TableRepository
{
    private readonly RestaurantReservationCoreContext _context;

    public TableRepository(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<Result<Table>> Create(int restaurantId, short capacity)
    {
        var restaurant = await _context.Restaurants.FindAsync(restaurantId);
        if (restaurant == null) return new NotFoundError("Restaurant.RestaurantId", "The provided RestaurantId doesn't exist");
        var table = new Table
        {
            RestaurantId = restaurantId,
            Capacity = capacity
        };

        _context.Tables.Add(table);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return table;
    }

    // Update
    public async Task<Result<Table>> Update(int tableId, short capacity)
    {
        var table = await _context.Tables.FindAsync(tableId);
        if (table == null) return new NotFoundError("Table.TableId", "The provided TableId doesn't exist");

        table.Capacity = capacity;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return table;
    }

    // Delete
    public async Task<bool> Delete(int tableId)
    {
        var table = await _context.Tables.FindAsync(tableId);
        if (table == null) return false;

        _context.Tables.Remove(table);
        await _context.SaveChangesAsync();
        return true;
    }

    // Read
    public async Task<Table?> GetById(int tableId)
    {
        return await _context.Tables.FindAsync(tableId);
    }

    public async Task<PaginatedResult<Table>> GetAllPaginated(int pageNumber, int pageSize)
    {
        var totalCount = await _context.Tables.CountAsync();
        var tables = await _context.Tables
            .OrderBy(c => c.TableId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return new PaginatedResult<Table> { Count = totalCount, Result = tables.AsReadOnly() };
    }
}
