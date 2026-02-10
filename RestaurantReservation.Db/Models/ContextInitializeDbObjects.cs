using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Views;

namespace RestaurantReservation.Db.Models;
public partial class RestaurantReservationCoreContext : DbContext
{
    public decimal CalculateRestaurantRevenue(int RestaurantId) =>
        Database.SqlQuery<decimal>($"SELECT dbo.fn_CalculateRestaurantRevenue({RestaurantId})").ToList().FirstOrDefault();
    partial void OnModelCreatingInitializeDbObjects(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReservationsInfoView>()
        .HasNoKey()
        .ToView(nameof(ReservationsInfoView));

        modelBuilder.Entity<EmployeesInfoView>()
        .HasNoKey()
        .ToView(nameof(EmployeesInfoView));

        modelBuilder.HasDbFunction(typeof(RestaurantReservationCoreContext)
        .GetMethod(nameof(CalculateRestaurantRevenue), [typeof(int)])!)
        .HasName("fn_CalculateRestaurantRevenue");
    }
}