using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class AddFunctions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            CREATE OR ALTER FUNCTION fn_CalculateRestaurantRevenue(@RestaurantId INT) 
            RETURNS decimal(18,2) AS
            BEGIN
                DECLARE @TotalRevenue DECIMAL(18, 2);
                SELECT @TotalRevenue = SUM(o.TotalAmount)
                FROM dbo.Orders o
                INNER JOIN dbo.Reservations r ON o.ReservationId = r.ReservationId
                WHERE r.RestaurantId = @RestaurantId;
                RETURN ISNULL(@TotalRevenue, 0);
            END;
            """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION fn_CalculateRestaurantRevenue;");
        }
    }
}
