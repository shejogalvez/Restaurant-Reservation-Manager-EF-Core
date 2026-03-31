using RestaurantReservation.Db.Models;

namespace RestaurantReservation.API.dto;

public class MenuItemDto
{
    public int ItemId { get; set; }

    public int RestaurantId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }
    internal static MenuItemDto FromModel(MenuItem item) => new()
    {
        ItemId = item.ItemId,
        RestaurantId = item.RestaurantId,
        Name = item.Name,
        Description = item.Description,
        Price = item.Price
    };
}