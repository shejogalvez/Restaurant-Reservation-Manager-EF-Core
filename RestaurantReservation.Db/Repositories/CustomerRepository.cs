using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Utils;

namespace RestaurantReservation.Db.Repositories;

public class CustomerRepository
{
    private readonly RestaurantReservationCoreContext _context;

    public CustomerRepository(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<Result<Customer>> Create(string firstName, string lastName, string? email = null, string? phoneNumber = null)
    {
        var customer = new Customer
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PhoneNumber = phoneNumber
        };

        _context.Customers.Add(customer);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return customer;
    }

    // Update
    public async Task<Result<Customer>> Update(int customerId, string firstName, string lastName, string? email = null, string? phoneNumber = null)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null) return new NotFoundError("Customer.CustomerId", "The provided CustomerId doesn't exist");

        customer.FirstName = firstName;
        customer.LastName = lastName;
        customer.Email = email;
        customer.PhoneNumber = phoneNumber;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while processing the request. Please try again.");
        }
        return customer;
    }

    // Delete
    public async Task<bool> Delete(int customerId)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null) return false;

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return true;
    }

    // Read
    public async Task<Customer?> GetById(int customerId)
    {
        return await _context.Customers.FindAsync(customerId);
    }

    public async Task<PaginatedResult<Customer>> GetAllPaginated(int pageNumber, int pageSize)
    {
        var totalCount = await _context.Customers.CountAsync();
        var customers = await _context.Customers
            .OrderBy(c => c.CustomerId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return new PaginatedResult<Customer> { Count = totalCount, Result = customers.AsReadOnly() };
    }

    // Queries
    public async Task<IReadOnlyCollection<Customer>> GetCustomersWithPartiesGreaterThan(int partySize)
    {
       return  [.. _context.Customers.FromSqlInterpolated($"sp_GetCustomersWithPartyGT {partySize}")];
    }
}
