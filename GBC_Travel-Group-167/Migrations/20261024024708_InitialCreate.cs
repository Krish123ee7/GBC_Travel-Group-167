using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GBC_Travel_Group_167.Migrations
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
                    FlightId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Airline = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    FlightNumber = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Origin = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Destination = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DepartureTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ArrivalTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Stops = table.Column<int>(type: "integer", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    SeatsAvailable = table.Column<int>(type: "integer", nullable: false),
                    ImageUrl = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flights", x => x.FlightId);
                });

            migrationBuilder.CreateTable(
                name: "Hotels",
                columns: table => new
                {
                    HotelId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    StarRating = table.Column<int>(type: "integer", nullable: false),
                    PricePerNight = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    RoomsAvailable = table.Column<int>(type: "integer", nullable: false),
                    Amenities = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ImageUrl = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotels", x => x.HotelId);
                });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "FlightId", "Airline", "ArrivalTime", "DepartureTime", "Destination", "FlightNumber", "ImageUrl", "Origin", "Price", "SeatsAvailable", "Stops" },
                values: new object[,]
                {
                    { 1, "Air Canada", new DateTime(2026, 11, 2, 10, 40, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 2, 8, 15, 0, 0, DateTimeKind.Utc), "Vancouver (YVR)", "AC123", null, "Toronto (YYZ)", 349m, 42, 0 },
                    { 2, "WestJet", new DateTime(2026, 11, 2, 13, 52, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 2, 11, 30, 0, 0, DateTimeKind.Utc), "Vancouver (YVR)", "WS705", null, "Toronto (YYZ)", 372m, 18, 0 },
                    { 3, "Porter", new DateTime(2026, 11, 2, 18, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 2, 14, 5, 0, 0, DateTimeKind.Utc), "Vancouver (YVR)", "PD511", null, "Toronto (YYZ)", 398m, 25, 1 },
                    { 4, "Air Canada", new DateTime(2026, 11, 2, 22, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 2, 19, 45, 0, 0, DateTimeKind.Utc), "Vancouver (YVR)", "AC131", null, "Toronto (YYZ)", 415m, 9, 0 },
                    { 5, "WestJet", new DateTime(2026, 11, 3, 8, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 3, 7, 0, 0, 0, DateTimeKind.Utc), "Montreal (YUL)", "WS210", null, "Toronto (YYZ)", 159m, 60, 0 },
                    { 6, "Air Canada", new DateTime(2026, 11, 4, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 4, 9, 30, 0, 0, DateTimeKind.Utc), "Calgary (YYC)", "AC455", null, "Montreal (YUL)", 389m, 0, 0 }
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "HotelId", "Address", "Amenities", "Description", "ImageUrl", "Location", "Name", "PricePerNight", "RoomsAvailable", "StarRating" },
                values: new object[,]
                {
                    { 1, "235 Queens Quay W", "Free Wi-Fi,Pool,Parking,Breakfast,Gym", "Waterfront hotel steps from the ferry docks and the CN Tower.", null, "Toronto, ON", "Harbourfront Inn", 189m, 12, 4 },
                    { 2, "120 Rue de la Commune", "Free Wi-Fi,Breakfast,Kitchenette", "Boutique suites in a restored building in Old Montreal.", null, "Montreal, QC", "Old Port Suites", 159m, 20, 3 },
                    { 3, "800 W Georgia St", "Free Wi-Fi,Pool,Spa,Gym,Restaurant", "Luxury downtown stay with mountain and harbour views.", null, "Vancouver, BC", "Pacific Crest Hotel", 329m, 6, 5 },
                    { 4, "55 9 Ave SE", "Free Wi-Fi,Parking,Breakfast", "Comfortable base near the Stampede grounds.", null, "Calgary, AB", "Prairie Lodge", 139m, 30, 3 },
                    { 5, "410 Dundas St W", "Free Wi-Fi,Parking", "Simple, affordable rooms close to transit.", null, "Toronto, ON", "Maple Leaf Budget Stay", 89m, 15, 2 },
                    { 6, "1 Front St E", "Free Wi-Fi,Pool,Spa,Gym,Parking", "Grand historic hotel; currently sold out, useful for testing availability.", null, "Toronto, ON", "Lakeview Grand", 299m, 0, 5 }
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
