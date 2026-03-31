using RestaurantReservation.Db.Models;

namespace RestaurantReservation.API.dto;
public class ReservationDto
{
    public int ReservationId { get; set; }

    public int CustomerId { get; set; }

    public int RestaurantId { get; set; }

    public int TableId { get; set; }

    public DateTime ReservationDate { get; set; }

    public short PartySize { get; set; }

    public static ReservationDto FromModel(Reservation reservation) => new()
    {
        ReservationId = reservation.ReservationId,
        CustomerId = reservation.CustomerId,
        RestaurantId = reservation.RestaurantId,
        TableId = reservation.TableId,
        ReservationDate = reservation.ReservationDate,
        PartySize = reservation.PartySize,
    };
}