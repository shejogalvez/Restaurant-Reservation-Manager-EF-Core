using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class AddProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            CREATE OR ALTER PROCEDURE sp_GetCustomersWithPartyGT(@party_n INT) AS
            BEGIN
                SELECT DISTINCT c.* 
                FROM dbo.Customers c
                INNER JOIN dbo.Reservations r ON c.CustomerId = r.CustomerId
                WHERE r.PartySize > @party_n;
            END;
            """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE sp_GetCustomersWithPartyGT;");
        }
    }
}
