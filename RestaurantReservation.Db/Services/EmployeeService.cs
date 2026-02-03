using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Services;

public class EmployeeService
{
    private readonly RestaurantReservationCoreContext _context;

    public EmployeeService(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<Employee> Create(int restaurantId, string firstName, string lastName, string position)
    {
        var employee = new Employee
        {
            RestaurantId = restaurantId,
            FirstName = firstName,
            LastName = lastName,
            Position = position
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    // Update
    public async Task<Employee?> Update(int employeeId, string firstName, string lastName, string position)
    {
        var employee = await _context.Employees.FindAsync(employeeId);
        if (employee == null) return null;

        employee.FirstName = firstName;
        employee.LastName = lastName;
        employee.Position = position;

        await _context.SaveChangesAsync();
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
}
