using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class AddData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Email", "FirstName", "LastName", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "customer1@example.com", "Emma", "Customer1", "(555) 1001" },
                    { 2, "customer2@example.com", "Liam", "Customer2", "(555) 1002" },
                    { 3, "customer3@example.com", "Olivia", "Customer3", "(555) 1003" },
                    { 4, "customer4@example.com", "Noah", "Customer4", "(555) 1004" },
                    { 5, "customer5@example.com", "Ava", "Customer5", "(555) 1005" },
                    { 6, "customer6@example.com", "Elijah", "Customer6", "(555) 1006" },
                    { 7, "customer7@example.com", "Sophia", "Customer7", "(555) 1007" },
                    { 8, "customer8@example.com", "Logan", "Customer8", "(555) 1008" },
                    { 9, "customer9@example.com", "Isabella", "Customer9", "(555) 1009" },
                    { 10, "customer10@example.com", "Lucas", "Customer10", "(555) 1010" },
                    { 11, "customer11@example.com", "Emma", "Customer11", "(555) 1011" },
                    { 12, "customer12@example.com", "Liam", "Customer12", "(555) 1012" },
                    { 13, "customer13@example.com", "Olivia", "Customer13", "(555) 1013" },
                    { 14, "customer14@example.com", "Noah", "Customer14", "(555) 1014" },
                    { 15, "customer15@example.com", "Ava", "Customer15", "(555) 1015" },
                    { 16, "customer16@example.com", "Elijah", "Customer16", "(555) 1016" },
                    { 17, "customer17@example.com", "Sophia", "Customer17", "(555) 1017" },
                    { 18, "customer18@example.com", "Logan", "Customer18", "(555) 1018" },
                    { 19, "customer19@example.com", "Isabella", "Customer19", "(555) 1019" },
                    { 20, "customer20@example.com", "Lucas", "Customer20", "(555) 1020" },
                    { 21, "customer21@example.com", "Emma", "Customer21", "(555) 1021" },
                    { 22, "customer22@example.com", "Liam", "Customer22", "(555) 1022" },
                    { 23, "customer23@example.com", "Olivia", "Customer23", "(555) 1023" },
                    { 24, "customer24@example.com", "Noah", "Customer24", "(555) 1024" },
                    { 25, "customer25@example.com", "Ava", "Customer25", "(555) 1025" },
                    { 26, "customer26@example.com", "Elijah", "Customer26", "(555) 1026" },
                    { 27, "customer27@example.com", "Sophia", "Customer27", "(555) 1027" },
                    { 28, "customer28@example.com", "Logan", "Customer28", "(555) 1028" },
                    { 29, "customer29@example.com", "Isabella", "Customer29", "(555) 1029" },
                    { 30, "customer30@example.com", "Lucas", "Customer30", "(555) 1030" },
                    { 31, "customer31@example.com", "Emma", "Customer31", "(555) 1031" },
                    { 32, "customer32@example.com", "Liam", "Customer32", "(555) 1032" },
                    { 33, "customer33@example.com", "Olivia", "Customer33", "(555) 1033" },
                    { 34, "customer34@example.com", "Noah", "Customer34", "(555) 1034" },
                    { 35, "customer35@example.com", "Ava", "Customer35", "(555) 1035" },
                    { 36, "customer36@example.com", "Elijah", "Customer36", "(555) 1036" },
                    { 37, "customer37@example.com", "Sophia", "Customer37", "(555) 1037" },
                    { 38, "customer38@example.com", "Logan", "Customer38", "(555) 1038" },
                    { 39, "customer39@example.com", "Isabella", "Customer39", "(555) 1039" },
                    { 40, "customer40@example.com", "Lucas", "Customer40", "(555) 1040" }
                });

            migrationBuilder.InsertData(
                table: "Restaurants",
                columns: new[] { "RestaurantId", "Address", "Name", "OpeningHours", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "123 Main St, Springfield", "The Copper Fork", "11:00-22:00", "(555) 123-4567" },
                    { 2, "78 Oak Avenue, Riverdale", "Olive & Oak", "10:00-21:00", "(555) 987-6543" },
                    { 3, "402 Harbor Rd, Bayview", "Blue Harbor Bistro", "12:00-23:00", "(555) 555-0101" },
                    { 4, "9 Spice Lane, Oldtown", "Saffron Table", "17:00-23:00", "(555) 222-3344" },
                    { 5, "210 Greenway Blvd, Midtown", "Green Garden Café", "08:00-16:00", "(555) 444-7788" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "FirstName", "LastName", "Position", "RestaurantId" },
                values: new object[,]
                {
                    { 1, "Sophia", "Reed", "Manager", 1 },
                    { 2, "Mason", "Clark", "HeadChef", 2 },
                    { 3, "Isabella", "Nguyen", "SousChef", 3 },
                    { 4, "Ethan", "Lopez", "VIPOrdersWaiter", 4 },
                    { 5, "Mia", "Patel", "StandardWaiter", 5 },
                    { 6, "Oliver", "Wong", "AssistantWaiter", 1 },
                    { 7, "Charlotte", "Kim", "Manager", 2 },
                    { 8, "Benjamin", "Singh", "HeadChef", 3 },
                    { 9, "Amelia", "Hernandez", "SousChef", 4 },
                    { 10, "James", "Turner", "VIPOrdersWaiter", 5 }
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "ItemId", "Description", "Name", "Price", "RestaurantId" },
                values: new object[,]
                {
                    { 1, "Roasted Salmon with house recipe", "Roasted Salmon", 5.75m, 1 },
                    { 2, "Grilled Chicken with house recipe", "Grilled Chicken", 6.50m, 2 },
                    { 3, "Crispy Caesar Salad with house recipe", "Crispy Caesar Salad", 7.25m, 3 },
                    { 4, "Pan-Seared Burger with house recipe", "Pan-Seared Burger", 8.00m, 4 },
                    { 5, "Herb-Crusted Margherita Pizza with house recipe", "Herb-Crusted Margherita Pizza", 8.75m, 5 },
                    { 6, "Smoked Pasta Carbonara with house recipe", "Smoked Pasta Carbonara", 9.50m, 1 },
                    { 7, "Glazed Clam Chowder with house recipe", "Glazed Clam Chowder", 10.25m, 2 },
                    { 8, "Charred Tikka Masala with house recipe", "Charred Tikka Masala", 11.00m, 3 },
                    { 9, "Spiced Avocado Toast with house recipe", "Spiced Avocado Toast", 11.75m, 4 },
                    { 10, "Fresh Lamb Chops with house recipe", "Fresh Lamb Chops", 12.50m, 5 },
                    { 11, "Roasted Salmon with house recipe", "Roasted Salmon", 13.25m, 1 },
                    { 12, "Grilled Chicken with house recipe", "Grilled Chicken", 14.00m, 2 },
                    { 13, "Crispy Caesar Salad with house recipe", "Crispy Caesar Salad", 14.75m, 3 },
                    { 14, "Pan-Seared Burger with house recipe", "Pan-Seared Burger", 15.50m, 4 },
                    { 15, "Herb-Crusted Margherita Pizza with house recipe", "Herb-Crusted Margherita Pizza", 16.25m, 5 },
                    { 16, "Smoked Pasta Carbonara with house recipe", "Smoked Pasta Carbonara", 17.00m, 1 },
                    { 17, "Glazed Clam Chowder with house recipe", "Glazed Clam Chowder", 17.75m, 2 },
                    { 18, "Charred Tikka Masala with house recipe", "Charred Tikka Masala", 18.50m, 3 },
                    { 19, "Spiced Avocado Toast with house recipe", "Spiced Avocado Toast", 19.25m, 4 },
                    { 20, "Fresh Lamb Chops with house recipe", "Fresh Lamb Chops", 5.00m, 5 },
                    { 21, "Roasted Salmon with house recipe", "Roasted Salmon", 5.75m, 1 },
                    { 22, "Grilled Chicken with house recipe", "Grilled Chicken", 6.50m, 2 },
                    { 23, "Crispy Caesar Salad with house recipe", "Crispy Caesar Salad", 7.25m, 3 },
                    { 24, "Pan-Seared Burger with house recipe", "Pan-Seared Burger", 8.00m, 4 },
                    { 25, "Herb-Crusted Margherita Pizza with house recipe", "Herb-Crusted Margherita Pizza", 8.75m, 5 },
                    { 26, "Smoked Pasta Carbonara with house recipe", "Smoked Pasta Carbonara", 9.50m, 1 },
                    { 27, "Glazed Clam Chowder with house recipe", "Glazed Clam Chowder", 10.25m, 2 },
                    { 28, "Charred Tikka Masala with house recipe", "Charred Tikka Masala", 11.00m, 3 },
                    { 29, "Spiced Avocado Toast with house recipe", "Spiced Avocado Toast", 11.75m, 4 },
                    { 30, "Fresh Lamb Chops with house recipe", "Fresh Lamb Chops", 12.50m, 5 },
                    { 31, "Roasted Salmon with house recipe", "Roasted Salmon", 13.25m, 1 },
                    { 32, "Grilled Chicken with house recipe", "Grilled Chicken", 14.00m, 2 },
                    { 33, "Crispy Caesar Salad with house recipe", "Crispy Caesar Salad", 14.75m, 3 },
                    { 34, "Pan-Seared Burger with house recipe", "Pan-Seared Burger", 15.50m, 4 },
                    { 35, "Herb-Crusted Margherita Pizza with house recipe", "Herb-Crusted Margherita Pizza", 16.25m, 5 },
                    { 36, "Smoked Pasta Carbonara with house recipe", "Smoked Pasta Carbonara", 17.00m, 1 },
                    { 37, "Glazed Clam Chowder with house recipe", "Glazed Clam Chowder", 17.75m, 2 },
                    { 38, "Charred Tikka Masala with house recipe", "Charred Tikka Masala", 18.50m, 3 },
                    { 39, "Spiced Avocado Toast with house recipe", "Spiced Avocado Toast", 19.25m, 4 },
                    { 40, "Fresh Lamb Chops with house recipe", "Fresh Lamb Chops", 5.00m, 5 },
                    { 41, "Roasted Salmon with house recipe", "Roasted Salmon", 5.75m, 1 },
                    { 42, "Grilled Chicken with house recipe", "Grilled Chicken", 6.50m, 2 },
                    { 43, "Crispy Caesar Salad with house recipe", "Crispy Caesar Salad", 7.25m, 3 },
                    { 44, "Pan-Seared Burger with house recipe", "Pan-Seared Burger", 8.00m, 4 },
                    { 45, "Herb-Crusted Margherita Pizza with house recipe", "Herb-Crusted Margherita Pizza", 8.75m, 5 },
                    { 46, "Smoked Pasta Carbonara with house recipe", "Smoked Pasta Carbonara", 9.50m, 1 },
                    { 47, "Glazed Clam Chowder with house recipe", "Glazed Clam Chowder", 10.25m, 2 },
                    { 48, "Charred Tikka Masala with house recipe", "Charred Tikka Masala", 11.00m, 3 },
                    { 49, "Spiced Avocado Toast with house recipe", "Spiced Avocado Toast", 11.75m, 4 },
                    { 50, "Fresh Lamb Chops with house recipe", "Fresh Lamb Chops", 12.50m, 5 },
                    { 51, "Roasted Salmon with house recipe", "Roasted Salmon", 13.25m, 1 },
                    { 52, "Grilled Chicken with house recipe", "Grilled Chicken", 14.00m, 2 },
                    { 53, "Crispy Caesar Salad with house recipe", "Crispy Caesar Salad", 14.75m, 3 },
                    { 54, "Pan-Seared Burger with house recipe", "Pan-Seared Burger", 15.50m, 4 },
                    { 55, "Herb-Crusted Margherita Pizza with house recipe", "Herb-Crusted Margherita Pizza", 16.25m, 5 },
                    { 56, "Smoked Pasta Carbonara with house recipe", "Smoked Pasta Carbonara", 17.00m, 1 },
                    { 57, "Glazed Clam Chowder with house recipe", "Glazed Clam Chowder", 17.75m, 2 },
                    { 58, "Charred Tikka Masala with house recipe", "Charred Tikka Masala", 18.50m, 3 },
                    { 59, "Spiced Avocado Toast with house recipe", "Spiced Avocado Toast", 19.25m, 4 },
                    { 60, "Fresh Lamb Chops with house recipe", "Fresh Lamb Chops", 5.00m, 5 },
                    { 61, "Roasted Salmon with house recipe", "Roasted Salmon", 5.75m, 1 },
                    { 62, "Grilled Chicken with house recipe", "Grilled Chicken", 6.50m, 2 },
                    { 63, "Crispy Caesar Salad with house recipe", "Crispy Caesar Salad", 7.25m, 3 },
                    { 64, "Pan-Seared Burger with house recipe", "Pan-Seared Burger", 8.00m, 4 },
                    { 65, "Herb-Crusted Margherita Pizza with house recipe", "Herb-Crusted Margherita Pizza", 8.75m, 5 },
                    { 66, "Smoked Pasta Carbonara with house recipe", "Smoked Pasta Carbonara", 9.50m, 1 },
                    { 67, "Glazed Clam Chowder with house recipe", "Glazed Clam Chowder", 10.25m, 2 },
                    { 68, "Charred Tikka Masala with house recipe", "Charred Tikka Masala", 11.00m, 3 },
                    { 69, "Spiced Avocado Toast with house recipe", "Spiced Avocado Toast", 11.75m, 4 },
                    { 70, "Fresh Lamb Chops with house recipe", "Fresh Lamb Chops", 12.50m, 5 },
                    { 71, "Roasted Salmon with house recipe", "Roasted Salmon", 13.25m, 1 },
                    { 72, "Grilled Chicken with house recipe", "Grilled Chicken", 14.00m, 2 },
                    { 73, "Crispy Caesar Salad with house recipe", "Crispy Caesar Salad", 14.75m, 3 },
                    { 74, "Pan-Seared Burger with house recipe", "Pan-Seared Burger", 15.50m, 4 },
                    { 75, "Herb-Crusted Margherita Pizza with house recipe", "Herb-Crusted Margherita Pizza", 16.25m, 5 },
                    { 76, "Smoked Pasta Carbonara with house recipe", "Smoked Pasta Carbonara", 17.00m, 1 },
                    { 77, "Glazed Clam Chowder with house recipe", "Glazed Clam Chowder", 17.75m, 2 },
                    { 78, "Charred Tikka Masala with house recipe", "Charred Tikka Masala", 18.50m, 3 },
                    { 79, "Spiced Avocado Toast with house recipe", "Spiced Avocado Toast", 19.25m, 4 },
                    { 80, "Fresh Lamb Chops with house recipe", "Fresh Lamb Chops", 5.00m, 5 },
                    { 81, "Roasted Salmon with house recipe", "Roasted Salmon", 5.75m, 1 },
                    { 82, "Grilled Chicken with house recipe", "Grilled Chicken", 6.50m, 2 },
                    { 83, "Crispy Caesar Salad with house recipe", "Crispy Caesar Salad", 7.25m, 3 },
                    { 84, "Pan-Seared Burger with house recipe", "Pan-Seared Burger", 8.00m, 4 },
                    { 85, "Herb-Crusted Margherita Pizza with house recipe", "Herb-Crusted Margherita Pizza", 8.75m, 5 },
                    { 86, "Smoked Pasta Carbonara with house recipe", "Smoked Pasta Carbonara", 9.50m, 1 },
                    { 87, "Glazed Clam Chowder with house recipe", "Glazed Clam Chowder", 10.25m, 2 },
                    { 88, "Charred Tikka Masala with house recipe", "Charred Tikka Masala", 11.00m, 3 },
                    { 89, "Spiced Avocado Toast with house recipe", "Spiced Avocado Toast", 11.75m, 4 },
                    { 90, "Fresh Lamb Chops with house recipe", "Fresh Lamb Chops", 12.50m, 5 },
                    { 91, "Roasted Salmon with house recipe", "Roasted Salmon", 13.25m, 1 },
                    { 92, "Grilled Chicken with house recipe", "Grilled Chicken", 14.00m, 2 },
                    { 93, "Crispy Caesar Salad with house recipe", "Crispy Caesar Salad", 14.75m, 3 },
                    { 94, "Pan-Seared Burger with house recipe", "Pan-Seared Burger", 15.50m, 4 },
                    { 95, "Herb-Crusted Margherita Pizza with house recipe", "Herb-Crusted Margherita Pizza", 16.25m, 5 },
                    { 96, "Smoked Pasta Carbonara with house recipe", "Smoked Pasta Carbonara", 17.00m, 1 },
                    { 97, "Glazed Clam Chowder with house recipe", "Glazed Clam Chowder", 17.75m, 2 },
                    { 98, "Charred Tikka Masala with house recipe", "Charred Tikka Masala", 18.50m, 3 },
                    { 99, "Spiced Avocado Toast with house recipe", "Spiced Avocado Toast", 19.25m, 4 },
                    { 100, "Fresh Lamb Chops with house recipe", "Fresh Lamb Chops", 5.00m, 5 }
                });

            migrationBuilder.InsertData(
                table: "Tables",
                columns: new[] { "TableId", "Capacity", "RestaurantId" },
                values: new object[,]
                {
                    { 1, (short)2, 1 },
                    { 2, (short)4, 2 },
                    { 3, (short)6, 3 },
                    { 4, (short)4, 4 },
                    { 5, (short)8, 5 },
                    { 6, (short)2, 1 },
                    { 7, (short)4, 2 },
                    { 8, (short)6, 3 },
                    { 9, (short)4, 4 },
                    { 10, (short)8, 5 }
                });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "ReservationId", "CustomerId", "PartySize", "ReservationDate", "RestaurantId", "TableId" },
                values: new object[,]
                {
                    { 1, 1, (short)1, new DateTime(2026, 3, 1, 17, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 2, 2, (short)2, new DateTime(2026, 3, 1, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 3, 3, (short)3, new DateTime(2026, 3, 1, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3 },
                    { 4, 4, (short)4, new DateTime(2026, 3, 1, 20, 0, 0, 0, DateTimeKind.Unspecified), 4, 4 },
                    { 5, 5, (short)5, new DateTime(2026, 3, 1, 21, 0, 0, 0, DateTimeKind.Unspecified), 5, 5 },
                    { 6, 6, (short)6, new DateTime(2026, 3, 2, 17, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 7, 7, (short)1, new DateTime(2026, 3, 2, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 8, 8, (short)2, new DateTime(2026, 3, 2, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3 },
                    { 9, 9, (short)3, new DateTime(2026, 3, 2, 20, 0, 0, 0, DateTimeKind.Unspecified), 4, 4 },
                    { 10, 10, (short)4, new DateTime(2026, 3, 2, 21, 0, 0, 0, DateTimeKind.Unspecified), 5, 5 },
                    { 11, 11, (short)5, new DateTime(2026, 3, 3, 17, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 12, 12, (short)6, new DateTime(2026, 3, 3, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 13, 13, (short)1, new DateTime(2026, 3, 3, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3 },
                    { 14, 14, (short)2, new DateTime(2026, 3, 3, 20, 0, 0, 0, DateTimeKind.Unspecified), 4, 4 },
                    { 15, 15, (short)3, new DateTime(2026, 3, 3, 21, 0, 0, 0, DateTimeKind.Unspecified), 5, 5 },
                    { 16, 16, (short)4, new DateTime(2026, 3, 4, 17, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 17, 17, (short)5, new DateTime(2026, 3, 4, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 18, 18, (short)6, new DateTime(2026, 3, 4, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3 },
                    { 19, 19, (short)1, new DateTime(2026, 3, 4, 20, 0, 0, 0, DateTimeKind.Unspecified), 4, 4 },
                    { 20, 20, (short)2, new DateTime(2026, 3, 4, 21, 0, 0, 0, DateTimeKind.Unspecified), 5, 5 },
                    { 21, 21, (short)3, new DateTime(2026, 3, 5, 17, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 22, 22, (short)4, new DateTime(2026, 3, 5, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 23, 23, (short)5, new DateTime(2026, 3, 5, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3 },
                    { 24, 24, (short)6, new DateTime(2026, 3, 5, 20, 0, 0, 0, DateTimeKind.Unspecified), 4, 4 },
                    { 25, 25, (short)1, new DateTime(2026, 3, 5, 21, 0, 0, 0, DateTimeKind.Unspecified), 5, 5 },
                    { 26, 26, (short)2, new DateTime(2026, 3, 6, 17, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 27, 27, (short)3, new DateTime(2026, 3, 6, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 28, 28, (short)4, new DateTime(2026, 3, 6, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3 },
                    { 29, 29, (short)5, new DateTime(2026, 3, 6, 20, 0, 0, 0, DateTimeKind.Unspecified), 4, 4 },
                    { 30, 30, (short)6, new DateTime(2026, 3, 6, 21, 0, 0, 0, DateTimeKind.Unspecified), 5, 5 },
                    { 31, 31, (short)1, new DateTime(2026, 3, 7, 17, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 32, 32, (short)2, new DateTime(2026, 3, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 33, 33, (short)3, new DateTime(2026, 3, 7, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3 },
                    { 34, 34, (short)4, new DateTime(2026, 3, 7, 20, 0, 0, 0, DateTimeKind.Unspecified), 4, 4 },
                    { 35, 35, (short)5, new DateTime(2026, 3, 7, 21, 0, 0, 0, DateTimeKind.Unspecified), 5, 5 },
                    { 36, 36, (short)6, new DateTime(2026, 3, 8, 17, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 37, 37, (short)1, new DateTime(2026, 3, 8, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 38, 38, (short)2, new DateTime(2026, 3, 8, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3 },
                    { 39, 39, (short)3, new DateTime(2026, 3, 8, 20, 0, 0, 0, DateTimeKind.Unspecified), 4, 4 },
                    { 40, 40, (short)4, new DateTime(2026, 3, 8, 21, 0, 0, 0, DateTimeKind.Unspecified), 5, 5 },
                    { 41, 1, (short)5, new DateTime(2026, 3, 9, 17, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 42, 2, (short)6, new DateTime(2026, 3, 9, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 43, 3, (short)1, new DateTime(2026, 3, 9, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3 },
                    { 44, 4, (short)2, new DateTime(2026, 3, 9, 20, 0, 0, 0, DateTimeKind.Unspecified), 4, 4 },
                    { 45, 5, (short)3, new DateTime(2026, 3, 9, 21, 0, 0, 0, DateTimeKind.Unspecified), 5, 5 },
                    { 46, 6, (short)4, new DateTime(2026, 3, 10, 17, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 47, 7, (short)5, new DateTime(2026, 3, 10, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 48, 8, (short)6, new DateTime(2026, 3, 10, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3 },
                    { 49, 9, (short)1, new DateTime(2026, 3, 10, 20, 0, 0, 0, DateTimeKind.Unspecified), 4, 4 },
                    { 50, 10, (short)2, new DateTime(2026, 3, 10, 21, 0, 0, 0, DateTimeKind.Unspecified), 5, 5 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "EmployeeId", "OrderDate", "ReservationId", "TotalAmount" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 3, 1, 17, 15, 0, 0, DateTimeKind.Unspecified), 1, 22.5m },
                    { 2, 2, new DateTime(2026, 3, 1, 18, 15, 0, 0, DateTimeKind.Unspecified), 2, 35.0m },
                    { 3, 3, new DateTime(2026, 3, 1, 19, 15, 0, 0, DateTimeKind.Unspecified), 3, 47.5m },
                    { 4, 4, new DateTime(2026, 3, 1, 20, 15, 0, 0, DateTimeKind.Unspecified), 4, 60.0m },
                    { 5, 5, new DateTime(2026, 3, 1, 21, 15, 0, 0, DateTimeKind.Unspecified), 5, 10.0m },
                    { 6, 6, new DateTime(2026, 3, 2, 17, 15, 0, 0, DateTimeKind.Unspecified), 6, 22.5m },
                    { 7, 7, new DateTime(2026, 3, 2, 18, 15, 0, 0, DateTimeKind.Unspecified), 7, 35.0m },
                    { 8, 8, new DateTime(2026, 3, 2, 19, 15, 0, 0, DateTimeKind.Unspecified), 8, 47.5m },
                    { 9, 9, new DateTime(2026, 3, 2, 20, 15, 0, 0, DateTimeKind.Unspecified), 9, 60.0m },
                    { 10, 10, new DateTime(2026, 3, 2, 21, 15, 0, 0, DateTimeKind.Unspecified), 10, 10.0m },
                    { 11, 1, new DateTime(2026, 3, 3, 17, 15, 0, 0, DateTimeKind.Unspecified), 11, 22.5m },
                    { 12, 2, new DateTime(2026, 3, 3, 18, 15, 0, 0, DateTimeKind.Unspecified), 12, 35.0m },
                    { 13, 3, new DateTime(2026, 3, 3, 19, 15, 0, 0, DateTimeKind.Unspecified), 13, 47.5m },
                    { 14, 4, new DateTime(2026, 3, 3, 20, 15, 0, 0, DateTimeKind.Unspecified), 14, 60.0m },
                    { 15, 5, new DateTime(2026, 3, 3, 21, 15, 0, 0, DateTimeKind.Unspecified), 15, 10.0m },
                    { 16, 6, new DateTime(2026, 3, 4, 17, 15, 0, 0, DateTimeKind.Unspecified), 16, 22.5m },
                    { 17, 7, new DateTime(2026, 3, 4, 18, 15, 0, 0, DateTimeKind.Unspecified), 17, 35.0m },
                    { 18, 8, new DateTime(2026, 3, 4, 19, 15, 0, 0, DateTimeKind.Unspecified), 18, 47.5m },
                    { 19, 9, new DateTime(2026, 3, 4, 20, 15, 0, 0, DateTimeKind.Unspecified), 19, 60.0m },
                    { 20, 10, new DateTime(2026, 3, 4, 21, 15, 0, 0, DateTimeKind.Unspecified), 20, 10.0m },
                    { 21, 1, new DateTime(2026, 3, 5, 17, 15, 0, 0, DateTimeKind.Unspecified), 21, 22.5m },
                    { 22, 2, new DateTime(2026, 3, 5, 18, 15, 0, 0, DateTimeKind.Unspecified), 22, 35.0m },
                    { 23, 3, new DateTime(2026, 3, 5, 19, 15, 0, 0, DateTimeKind.Unspecified), 23, 47.5m },
                    { 24, 4, new DateTime(2026, 3, 5, 20, 15, 0, 0, DateTimeKind.Unspecified), 24, 60.0m },
                    { 25, 5, new DateTime(2026, 3, 5, 21, 15, 0, 0, DateTimeKind.Unspecified), 25, 10.0m },
                    { 26, 6, new DateTime(2026, 3, 6, 17, 15, 0, 0, DateTimeKind.Unspecified), 26, 22.5m },
                    { 27, 7, new DateTime(2026, 3, 6, 18, 15, 0, 0, DateTimeKind.Unspecified), 27, 35.0m },
                    { 28, 8, new DateTime(2026, 3, 6, 19, 15, 0, 0, DateTimeKind.Unspecified), 28, 47.5m },
                    { 29, 9, new DateTime(2026, 3, 6, 20, 15, 0, 0, DateTimeKind.Unspecified), 29, 60.0m },
                    { 30, 10, new DateTime(2026, 3, 6, 21, 15, 0, 0, DateTimeKind.Unspecified), 30, 10.0m },
                    { 31, 1, new DateTime(2026, 3, 7, 17, 15, 0, 0, DateTimeKind.Unspecified), 31, 22.5m },
                    { 32, 2, new DateTime(2026, 3, 7, 18, 15, 0, 0, DateTimeKind.Unspecified), 32, 35.0m },
                    { 33, 3, new DateTime(2026, 3, 7, 19, 15, 0, 0, DateTimeKind.Unspecified), 33, 47.5m },
                    { 34, 4, new DateTime(2026, 3, 7, 20, 15, 0, 0, DateTimeKind.Unspecified), 34, 60.0m },
                    { 35, 5, new DateTime(2026, 3, 7, 21, 15, 0, 0, DateTimeKind.Unspecified), 35, 10.0m },
                    { 36, 6, new DateTime(2026, 3, 8, 17, 15, 0, 0, DateTimeKind.Unspecified), 36, 22.5m },
                    { 37, 7, new DateTime(2026, 3, 8, 18, 15, 0, 0, DateTimeKind.Unspecified), 37, 35.0m },
                    { 38, 8, new DateTime(2026, 3, 8, 19, 15, 0, 0, DateTimeKind.Unspecified), 38, 47.5m },
                    { 39, 9, new DateTime(2026, 3, 8, 20, 15, 0, 0, DateTimeKind.Unspecified), 39, 60.0m },
                    { 40, 10, new DateTime(2026, 3, 8, 21, 15, 0, 0, DateTimeKind.Unspecified), 40, 10.0m },
                    { 41, 1, new DateTime(2026, 3, 9, 17, 15, 0, 0, DateTimeKind.Unspecified), 41, 22.5m },
                    { 42, 2, new DateTime(2026, 3, 9, 18, 15, 0, 0, DateTimeKind.Unspecified), 42, 35.0m },
                    { 43, 3, new DateTime(2026, 3, 9, 19, 15, 0, 0, DateTimeKind.Unspecified), 43, 47.5m },
                    { 44, 4, new DateTime(2026, 3, 9, 20, 15, 0, 0, DateTimeKind.Unspecified), 44, 60.0m },
                    { 45, 5, new DateTime(2026, 3, 9, 21, 15, 0, 0, DateTimeKind.Unspecified), 45, 10.0m },
                    { 46, 6, new DateTime(2026, 3, 10, 17, 15, 0, 0, DateTimeKind.Unspecified), 46, 22.5m },
                    { 47, 7, new DateTime(2026, 3, 10, 18, 15, 0, 0, DateTimeKind.Unspecified), 47, 35.0m },
                    { 48, 8, new DateTime(2026, 3, 10, 19, 15, 0, 0, DateTimeKind.Unspecified), 48, 47.5m },
                    { 49, 9, new DateTime(2026, 3, 10, 20, 15, 0, 0, DateTimeKind.Unspecified), 49, 60.0m },
                    { 50, 10, new DateTime(2026, 3, 10, 21, 15, 0, 0, DateTimeKind.Unspecified), 50, 10.0m }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "OrderItemId", "ItemId", "OrderId", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 1, 1 },
                    { 2, 2, 2, 2 },
                    { 3, 3, 3, 3 },
                    { 4, 4, 4, 1 },
                    { 5, 5, 5, 2 },
                    { 6, 6, 6, 3 },
                    { 7, 7, 7, 1 },
                    { 8, 8, 8, 2 },
                    { 9, 9, 9, 3 },
                    { 10, 10, 10, 1 },
                    { 11, 11, 11, 2 },
                    { 12, 12, 12, 3 },
                    { 13, 13, 13, 1 },
                    { 14, 14, 14, 2 },
                    { 15, 15, 15, 3 },
                    { 16, 16, 16, 1 },
                    { 17, 17, 17, 2 },
                    { 18, 18, 18, 3 },
                    { 19, 19, 19, 1 },
                    { 20, 20, 20, 2 },
                    { 21, 21, 21, 3 },
                    { 22, 22, 22, 1 },
                    { 23, 23, 23, 2 },
                    { 24, 24, 24, 3 },
                    { 25, 25, 25, 1 },
                    { 26, 26, 26, 2 },
                    { 27, 27, 27, 3 },
                    { 28, 28, 28, 1 },
                    { 29, 29, 29, 2 },
                    { 30, 30, 30, 3 },
                    { 31, 31, 31, 1 },
                    { 32, 32, 32, 2 },
                    { 33, 33, 33, 3 },
                    { 34, 34, 34, 1 },
                    { 35, 35, 35, 2 },
                    { 36, 36, 36, 3 },
                    { 37, 37, 37, 1 },
                    { 38, 38, 38, 2 },
                    { 39, 39, 39, 3 },
                    { 40, 40, 40, 1 },
                    { 41, 41, 41, 2 },
                    { 42, 42, 42, 3 },
                    { 43, 43, 43, 1 },
                    { 44, 44, 44, 2 },
                    { 45, 45, 45, 3 },
                    { 46, 46, 46, 1 },
                    { 47, 47, 47, 2 },
                    { 48, 48, 48, 3 },
                    { 49, 49, 49, 1 },
                    { 50, 50, 50, 2 },
                    { 51, 51, 1, 3 },
                    { 52, 52, 2, 1 },
                    { 53, 53, 3, 2 },
                    { 54, 54, 4, 3 },
                    { 55, 55, 5, 1 },
                    { 56, 56, 6, 2 },
                    { 57, 57, 7, 3 },
                    { 58, 58, 8, 1 },
                    { 59, 59, 9, 2 },
                    { 60, 60, 10, 3 },
                    { 61, 61, 11, 1 },
                    { 62, 62, 12, 2 },
                    { 63, 63, 13, 3 },
                    { 64, 64, 14, 1 },
                    { 65, 65, 15, 2 },
                    { 66, 66, 16, 3 },
                    { 67, 67, 17, 1 },
                    { 68, 68, 18, 2 },
                    { 69, 69, 19, 3 },
                    { 70, 70, 20, 1 },
                    { 71, 71, 21, 2 },
                    { 72, 72, 22, 3 },
                    { 73, 73, 23, 1 },
                    { 74, 74, 24, 2 },
                    { 75, 75, 25, 3 },
                    { 76, 76, 26, 1 },
                    { 77, 77, 27, 2 },
                    { 78, 78, 28, 3 },
                    { 79, 79, 29, 1 },
                    { 80, 80, 30, 2 },
                    { 81, 81, 31, 3 },
                    { 82, 82, 32, 1 },
                    { 83, 83, 33, 2 },
                    { 84, 84, 34, 3 },
                    { 85, 85, 35, 1 },
                    { 86, 86, 36, 2 },
                    { 87, 87, 37, 3 },
                    { 88, 88, 38, 1 },
                    { 89, 89, 39, 2 },
                    { 90, 90, 40, 3 },
                    { 91, 91, 41, 1 },
                    { 92, 92, 42, 2 },
                    { 93, 93, 43, 3 },
                    { 94, 94, 44, 1 },
                    { 95, 95, 45, 2 },
                    { 96, 96, 46, 3 },
                    { 97, 97, 47, 1 },
                    { 98, 98, 48, 2 },
                    { 99, 99, 49, 3 },
                    { 100, 100, 50, 1 },
                    { 101, 1, 1, 2 },
                    { 102, 2, 2, 3 },
                    { 103, 3, 3, 1 },
                    { 104, 4, 4, 2 },
                    { 105, 5, 5, 3 },
                    { 106, 6, 6, 1 },
                    { 107, 7, 7, 2 },
                    { 108, 8, 8, 3 },
                    { 109, 9, 9, 1 },
                    { 110, 10, 10, 2 },
                    { 111, 11, 11, 3 },
                    { 112, 12, 12, 1 },
                    { 113, 13, 13, 2 },
                    { 114, 14, 14, 3 },
                    { 115, 15, 15, 1 },
                    { 116, 16, 16, 2 },
                    { 117, 17, 17, 3 },
                    { 118, 18, 18, 1 },
                    { 119, 19, 19, 2 },
                    { 120, 20, 20, 3 },
                    { 121, 21, 21, 1 },
                    { 122, 22, 22, 2 },
                    { 123, 23, 23, 3 },
                    { 124, 24, 24, 1 },
                    { 125, 25, 25, 2 },
                    { 126, 26, 26, 3 },
                    { 127, 27, 27, 1 },
                    { 128, 28, 28, 2 },
                    { 129, 29, 29, 3 },
                    { 130, 30, 30, 1 },
                    { 131, 31, 31, 2 },
                    { 132, 32, 32, 3 },
                    { 133, 33, 33, 1 },
                    { 134, 34, 34, 2 },
                    { 135, 35, 35, 3 },
                    { 136, 36, 36, 1 },
                    { 137, 37, 37, 2 },
                    { 138, 38, 38, 3 },
                    { 139, 39, 39, 1 },
                    { 140, 40, 40, 2 },
                    { 141, 41, 41, 3 },
                    { 142, 42, 42, 1 },
                    { 143, 43, 43, 2 },
                    { 144, 44, 44, 3 },
                    { 145, 45, 45, 1 },
                    { 146, 46, 46, 2 },
                    { 147, 47, 47, 3 },
                    { 148, 48, 48, 1 },
                    { 149, 49, 49, 2 },
                    { 150, 50, 50, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "OrderItemId",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Tables",
                keyColumn: "TableId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Tables",
                keyColumn: "TableId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Tables",
                keyColumn: "TableId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Tables",
                keyColumn: "TableId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Tables",
                keyColumn: "TableId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "ItemId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Tables",
                keyColumn: "TableId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tables",
                keyColumn: "TableId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tables",
                keyColumn: "TableId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Tables",
                keyColumn: "TableId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Tables",
                keyColumn: "TableId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "RestaurantId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "RestaurantId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "RestaurantId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "RestaurantId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "RestaurantId",
                keyValue: 5);
        }
    }
}
