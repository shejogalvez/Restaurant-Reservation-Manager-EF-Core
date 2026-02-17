using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;
public class OrderWithItems
{
    public int OrderId { get; set; }

    public int? ReservationId { get; set; }

    public int EmployeeId { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public required List<OrderedItems> Items { get; set; }
}

public class OrderedItems
{
    public int Quantity {get; set; }

    public int ItemId { get; set; }

    public int RestaurantId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal UnitPrice { get; set; }
}
