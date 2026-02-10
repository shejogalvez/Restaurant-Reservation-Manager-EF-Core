using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Views;

public partial class ReservationsInfoView
{
    public int ReservationId { get; set; }
    public int TableId { get; set; }
    public DateTime ReservationDate { get; set; }
    public short PartySize { get; set; }
    public int CustomerId { get; set; }
    public string? Email { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? CustomerPhoneNumber { get; set; }
    public int RestaurantId { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string? RestaurantPhoneNumber { get; set; }
    public string? OpeningHours { get; set; }
}
