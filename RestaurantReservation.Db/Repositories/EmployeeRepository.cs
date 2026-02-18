using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Views;
using RestaurantReservation.Db.Utils;

namespace RestaurantReservation.Db.Repositories;

public class EmployeeRepository
{
    private readonly RestaurantReservationCoreContext _context;

    public EmployeeRepository(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<Result<Employee>> Create(int restaurantId, string firstName, string lastName, string position)
    {
        var restaurant = await _context.Restaurants.FindAsync(restaurantId);
        if (restaurant == null) return new NotFoundError("Restaurant.RestaurantId", "The provided RestaurantId doesn't exist");
        var employee = new Employee
        {
            RestaurantId = restaurantId,
            FirstName = firstName,
            LastName = lastName,
            Position = position
        };

        _context.Employees.Add(employee);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return employee;
    }

    // Update
    public async Task<Result<Employee>> Update(int employeeId, string firstName, string lastName, string position)
    {
        var employee = await _context.Employees.FindAsync(employeeId);
        if (employee == null) return new NotFoundError("Employee.EmployeeId", "The provided EmployeeId doesn't exist");

        employee.FirstName = firstName;
        employee.LastName = lastName;
        employee.Position = position;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return employee;
    }

    // Delete
    public async Task<bool> Delete(int employeeId)
    {
        var employee = await _context.Employees.FindAsync(employeeId);
        if (employee == null) return false;

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return true;
    }

    // Read
    public async Task<Employee?> GetById(int employeeId)
    {
        return await _context.Employees.FindAsync(employeeId);
    }

    public async Task<PaginatedResult<Employee>> GetAllPaginated(int pageNumber, int pageSize)
    {
        var totalCount = await _context.Employees.CountAsync();
        var employees = await _context.Employees
            .OrderBy(c => c.EmployeeId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return new PaginatedResult<Employee> { Count = totalCount, Result = employees.AsReadOnly() };
    }

    // Queries
    /// <summary>
    /// This method retrieves all employees who hold the position of "Manager."
    /// </summary>
    public async Task<IReadOnlyCollection<Employee>> ListManagers()
    {
        return [.. _context.Employees.Where(e => e.Position == "Manager")];
    }
    /// <summary>
    /// This method takes an employee identifier as a parameter and calculates 
    /// the average order amount for that specific employee.
    /// </summary>
    /// <param name="EmployeeId">Employee identifier</param>
    public async Task<Result<decimal>> CalculateAverageOrderAmount(int EmployeeId)
    {
        if (!await _context.Orders.AnyAsync(o => o.EmployeeId == EmployeeId))
        {
            return new NotFoundError("Order.EmployeeId", "There are no orders associated with the provided EmployeeId");
        }
        return await _context.Orders.Where(o => o.EmployeeId == EmployeeId).AverageAsync(o => o.TotalAmount);
    }

    public async Task<IAsyncEnumerable<EmployeesInfoView>> ShowEmployeesWithRestaurant()
    {
        return _context.EmployeesInfo.AsAsyncEnumerable();
    }
}
