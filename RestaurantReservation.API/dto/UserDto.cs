using RestaurantReservation.Db.Models;

namespace RestaurantReservation.API.dto;
public class UserDto
{
    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;
}