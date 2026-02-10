using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                @"CREATE VIEW ReservationsInfoView AS
                SELECT [ReservationId]
                    ,[TableId]
                    ,[ReservationDate]
                    ,[PartySize]
                    ,c.CustomerId, c.Email, c.FirstName, c.LastName, c.PhoneNumber CustomerPhoneNumber
                    ,r.RestaurantId, r.Name, r.Address, r.PhoneNumber RestaurantPhoneNumber, r.OpeningHours
                FROM [RestaurantReservationCore].[dbo].[Reservations]
                LEFT JOIN [RestaurantReservationCore].[dbo].[Customers] c ON [Reservations].CustomerId = c.CustomerId
                LEFT JOIN [RestaurantReservationCore].[dbo].[Restaurants] r ON [Reservations].RestaurantId = r.RestaurantId;"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW ReservationsInfoView;");
        }
    }
}
