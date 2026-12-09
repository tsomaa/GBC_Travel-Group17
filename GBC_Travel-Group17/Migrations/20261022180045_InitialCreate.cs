using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GBC_Travel_Group17.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Flights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Airline = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FlightNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Origin = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Destination = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DepartureTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ArrivalTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SeatsAvailable = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flights", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hotels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StarRating = table.Column<int>(type: "int", nullable: false),
                    PricePerNight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RoomsAvailable = table.Column<int>(type: "int", nullable: false),
                    Amenities = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotels", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "Id", "Airline", "ArrivalTime", "DepartureTime", "Destination", "FlightNumber", "Origin", "Price", "SeatsAvailable" },
                values: new object[,]
                {
                    { 1, "Air Mauritius", new DateTime(2026, 10, 28, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7228), new DateTime(2026, 10, 27, 14, 0, 45, 315, DateTimeKind.Local).AddTicks(9602), "Mauritius", "MK201", "Toronto", 1450.00m, 14 },
                    { 2, "Emirates", new DateTime(2026, 10, 30, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7467), new DateTime(2026, 10, 29, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7462), "Mauritius", "EK701", "Toronto", 1750.50m, 8 },
                    { 3, "Lao Airlines", new DateTime(2026, 10, 26, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7471), new DateTime(2026, 10, 25, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7469), "Laos", "QV102", "Vancouver", 1120.00m, 22 },
                    { 4, "Thai Airways", new DateTime(2026, 10, 27, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7473), new DateTime(2026, 10, 26, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7472), "Laos", "TG574", "Toronto", 1299.99m, 5 },
                    { 5, "Philippine Airlines", new DateTime(2026, 10, 25, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7487), new DateTime(2026, 10, 24, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7486), "Philippines", "PR118", "Vancouver", 980.00m, 45 },
                    { 6, "Cebu Pacific", new DateTime(2026, 10, 29, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7490), new DateTime(2026, 10, 28, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7489), "Philippines", "5J571", "Toronto", 840.75m, 60 },
                    { 7, "Singapore Airlines", new DateTime(2026, 10, 31, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7492), new DateTime(2026, 10, 30, 14, 0, 45, 317, DateTimeKind.Local).AddTicks(7491), "Philippines", "SQ802", "Vancouver", 1050.00m, 15 },
                    { 8, "Spirit", new DateTime(2026, 10, 27, 17, 45, 45, 317, DateTimeKind.Local).AddTicks(7502), new DateTime(2026, 10, 27, 16, 30, 45, 317, DateTimeKind.Local).AddTicks(7494), "New York", "SP001", "Toronto", 512.00m, 65 },
                    { 9, "WestJet", new DateTime(2026, 10, 27, 17, 50, 45, 317, DateTimeKind.Local).AddTicks(7506), new DateTime(2026, 10, 27, 16, 30, 45, 317, DateTimeKind.Local).AddTicks(7505), "New York", "WJ234", "Toronto", 500.00m, 40 }
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "Amenities", "City", "Country", "Name", "PricePerNight", "RoomsAvailable", "StarRating" },
                values: new object[,]
                {
                    { 1, "Infinity Pool, Beach Front, Spa, Free WiFi", "Grand Baie", "Mauritius", "Grand Baie Luxury Resort & Spa", 320.00m, 12, 5 },
                    { 2, "Tropical Garden, Free Parking, Pool", "Grand Baie", "Mauritius", "Coin de Mire Eco-Lodge", 110.00m, 18, 3 },
                    { 3, "Free Breakfast, Bicycle Rentals, Garden", "Luang Prabang", "Laos", "Mekong Oasis Heritage Inn", 115.00m, 25, 4 },
                    { 4, "Boutique Spa, Library, Restaurant, Swim-up Bar", "Luang Prabang", "Laos", "Luang Prabang Sanctuary Hotel", 210.00m, 6, 5 },
                    { 5, "Private Beach, Scuba Gear, Rooftop Bar", "Palawan", "Philippines", "Palawan Paradise Island Villas", 245.50m, 5, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Flights");

            migrationBuilder.DropTable(
                name: "Hotels");
        }
    }
}
