using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Utils;
using RestaurantReservation.Db.Views;

namespace RestaurantReservation.Db.Repositories;

public class ReservationRepository
{
    private readonly RestaurantReservationCoreContext _context;

    public ReservationRepository(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<Result<Reservation>> Create(int customerId, int tableId, DateTime reservationDate, short partySize)
    {
        var table = await _context.Tables.FindAsync(tableId);
        if (table is null) return new NotFoundError("Reservation.TableId", "The provided TableId doesn't exist");
        var Customer = await _context.Customers.FindAsync(tableId);
        if (Customer is null) return new NotFoundError("Reservation.CustomerId", "The provided Customerid doesn't exist");
        var reservation = new Reservation
        {
            CustomerId = customerId,
            RestaurantId = table.RestaurantId,
            TableId = tableId,
            ReservationDate = reservationDate,
            PartySize = partySize
        };

        _context.Reservations.Add(reservation);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while creating the reservation. Please try again.");
        }
        return reservation;
    }

    // Update
    public async Task<Result<Reservation>> Update(int reservationId, int customerId, int tableId, DateTime reservationDate, short partySize)
    {
        var reservation = await _context.Reservations.FindAsync(reservationId);
        if (reservation == null) return new NotFoundError("Reservation.ReservationId", "The provided Reservationid doesn't exist");

        var table = await _context.Tables.FindAsync(tableId);
        if (table is null) return new NotFoundError("Reservation.TableId", "The provided TableId doesn't exist");
        reservation.RestaurantId = table.RestaurantId;
        reservation.CustomerId = customerId;
        reservation.TableId = tableId;
        reservation.ReservationDate = reservationDate;
        reservation.PartySize = partySize;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Error.Failure("DbError", "An error occurred while creating the reservation. Please try again.");
        }
        return reservation;
    }

    // Delete
    public async Task<bool> Delete(int reservationId)
    {
        var reservation = await _context.Reservations.FindAsync(reservationId);
        if (reservation == null) return false;

        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync();
        return true;
    }

    // Read
    public async Task<Reservation?> GetById(int reservationId)
    {
        return await _context.Reservations.FindAsync(reservationId);
    }

    public async Task<PaginatedResult<Reservation>> GetAllPaginated(int pageNumber, int pageSize)
    {
        var totalCount = await _context.Reservations.CountAsync();
        var reservations = await _context.Reservations
            .OrderBy(c => c.ReservationId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return new PaginatedResult<Reservation> { Count = totalCount, Result = reservations.AsReadOnly() };
    }

    // Queries
    /// <summary>
    /// This method takes a customer identifier as a parameter and 
    /// returns a list of reservations made by that particular customer.
    /// </summary>
    /// <param name="CustomerId">Customer identifier</param>
    public async Task<IReadOnlyCollection<Reservation>> GetReservationsByCustomer(int CustomerId)
    {
        return [.. _context.Reservations.Where(r => r.CustomerId == CustomerId)];
    }
    /// <summary>
    /// This method takes a reservation identifier as a parameter and lists the orders placed on that 
    /// specific reservation along with the associated menu items.
    /// </summary>
    /// <param name="ReservationId">Reservation identifier</param>
    public async Task<IReadOnlyCollection<Order>> ListOrdersAndMenuItems(int ReservationId)
    {
        return [.. _context.Orders.Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Item)
            .Where(r => r.ReservationId == ReservationId)
        ];
    }
    public async Task<IReadOnlyCollection<OrderWithItems>> ListOrdersAndMenuItemsv2(int ReservationId)
    {
        return [.. _context.Orders
            .Where(r => r.ReservationId == ReservationId)
            .Select(o => new OrderWithItems()
            {
                OrderId = o.OrderId,
                ReservationId = o.ReservationId,
                EmployeeId = o.EmployeeId,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Items = o.OrderItems.Select(oi => new OrderedItems
                {
                    Quantity = oi.Quantity,
                    ItemId = oi.ItemId,
                    RestaurantId = oi.Item.RestaurantId,
                    Name = oi.Item.Name,
                    Description = oi.Item.Description,
                    UnitPrice = oi.Item.Price,
                }).ToList()
            })
        ];
    }

    // Views
    public async Task<IAsyncEnumerable<ReservationsInfoView>> ShowReservationsWithRestaurantsAndCustomers()
    {
        return _context.ReservationsInfo.AsAsyncEnumerable();
    }
}
