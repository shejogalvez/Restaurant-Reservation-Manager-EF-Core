using RestaurantReservation.Db.Models;

namespace RestaurantReservation.API.dto;
public class EmployeeDto
{
    public int EmployeeId { get; set; }

    public int RestaurantId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Position { get; set; } = null!;

    public static EmployeeDto FromModel(Employee employee) => new()
    {
        EmployeeId = employee.EmployeeId,
        RestaurantId = employee.RestaurantId,
        FirstName = employee.FirstName,
        LastName = employee.LastName,
        Position = employee.Position
    };
}