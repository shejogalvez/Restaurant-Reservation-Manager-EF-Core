namespace RestaurantReservation.Db.Repositories;
public class PaginatedResult<T>
{
    public required int Count { get; init; }
    public required IReadOnlyCollection<T> Result { get; init; }
}