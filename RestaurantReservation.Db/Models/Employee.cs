using System;
using System.Collections.Generic;

namespace RestaurantReservation.Db.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public int RestaurantId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Position { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Restaurant Restaurant { get; set; } = null!;
}
