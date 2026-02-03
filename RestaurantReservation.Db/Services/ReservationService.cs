using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Services;

public class ReservationService
{
    private readonly RestaurantReservationCoreContext _context;

    public ReservationService(RestaurantReservationCoreContext context)
    {
        _context = context;
    }

    // Create
    public async Task<Reservation> Create(int customerId, int restaurantId, int tableId, DateTime reservationDate, short partySize)
    {
        var reservation = new Reservation
        {
            CustomerId = customerId,
            RestaurantId = restaurantId,
            TableId = tableId,
            ReservationDate = reservationDate,
            PartySize = partySize
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();
        return reservation;
    }

    // Update
    public async Task<Reservation?> Update(int reservationId, int tableId, DateTime reservationDate, short partySize)
    {
        var reservation = await _context.Reservations.FindAsync(reservationId);
        if (reservation == null) return null;

        reservation.TableId = tableId;
        reservation.ReservationDate = reservationDate;
        reservation.PartySize = partySize;

        await _context.SaveChangesAsync();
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
}
