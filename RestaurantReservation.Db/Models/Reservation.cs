using System;
using System.Collections.Generic;

namespace RestaurantReservation.Db.Models;

public partial class Reservation
{
    public int ReservationId { get; set; }

    public int CustomerId { get; set; }

    public int RestaurantId { get; set; }

    public int TableId { get; set; }

    public DateTime ReservationDate { get; set; }

    public short PartySize { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Restaurant Restaurant { get; set; } = null!;

    public virtual Table Table { get; set; } = null!;
}
