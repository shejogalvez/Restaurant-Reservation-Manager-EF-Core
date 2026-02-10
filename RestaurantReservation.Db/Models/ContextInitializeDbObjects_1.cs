using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Views;

namespace RestaurantReservation.Db.Models;
public partial class RestaurantReservationCoreContext : DbContext
{
    partial void OnModelCreatingInitializeDbObjects(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReservationsInfoView>()
        .HasNoKey()
        .ToView(nameof(ReservationsInfoView));

        modelBuilder.Entity<EmployeesInfoView>()
        .HasNoKey()
        .ToView(nameof(EmployeesInfoView));
    }
}