using GBC_Travel_Group_167.Models;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_167.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Flight> Flights { get; set; }
        public DbSet<Hotel> Hotels { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Flight>().HasData(
                new Flight { FlightId = 1, Airline = "Air Canada", FlightNumber = "AC123", Origin = "Toronto (YYZ)", Destination = "Vancouver (YVR)", DepartureTime = new DateTime(2026, 11, 2, 8, 15, 0,DateTimeKind.Utc), ArrivalTime = new DateTime(2026, 11, 2, 10, 40, 0,DateTimeKind.Utc), Stops = 0, Price = 349m, SeatsAvailable = 42 },
                new Flight { FlightId = 2, Airline = "WestJet", FlightNumber = "WS705", Origin = "Toronto (YYZ)", Destination = "Vancouver (YVR)", DepartureTime = new DateTime(2026, 11, 2, 11, 30, 0,DateTimeKind.Utc), ArrivalTime = new DateTime(2026, 11, 2, 13, 52, 0,DateTimeKind.Utc), Stops = 0, Price = 372m, SeatsAvailable = 18 },
                new Flight { FlightId = 3, Airline = "Porter", FlightNumber = "PD511", Origin = "Toronto (YYZ)", Destination = "Vancouver (YVR)", DepartureTime = new DateTime(2026, 11, 2, 14, 5, 0,DateTimeKind.Utc), ArrivalTime = new DateTime(2026, 11, 2, 18, 20, 0,DateTimeKind.Utc), Stops = 1, Price = 398m, SeatsAvailable = 25 },
                new Flight { FlightId = 4, Airline = "Air Canada", FlightNumber = "AC131", Origin = "Toronto (YYZ)", Destination = "Vancouver (YVR)", DepartureTime = new DateTime(2026, 11, 2, 19, 45, 0,DateTimeKind.Utc), ArrivalTime = new DateTime(2026, 11, 2, 22, 10, 0,DateTimeKind.Utc), Stops = 0, Price = 415m, SeatsAvailable = 9 },
                new Flight { FlightId = 5, Airline = "WestJet", FlightNumber = "WS210", Origin = "Toronto (YYZ)", Destination = "Montreal (YUL)", DepartureTime = new DateTime(2026, 11, 3, 7, 0, 0,DateTimeKind.Utc), ArrivalTime = new DateTime(2026, 11, 3, 8, 20, 0,DateTimeKind.Utc), Stops = 0, Price = 159m, SeatsAvailable = 60 },
                new Flight { FlightId = 6, Airline = "Air Canada", FlightNumber = "AC455", Origin = "Montreal (YUL)", Destination = "Calgary (YYC)", DepartureTime = new DateTime(2026, 11, 4, 9, 30, 0,DateTimeKind.Utc), ArrivalTime = new DateTime(2026, 11, 4, 12, 0, 0,DateTimeKind.Utc), Stops = 0, Price = 389m, SeatsAvailable = 0 }
            );

            modelBuilder.Entity<Hotel>().HasData(
                new Hotel { HotelId = 1, Name = "Harbourfront Inn", Location = "Toronto, ON", Address = "235 Queens Quay W", StarRating = 4, PricePerNight = 189m, RoomsAvailable = 12, Amenities = "Free Wi-Fi,Pool,Parking,Breakfast,Gym", Description = "Waterfront hotel steps from the ferry docks and the CN Tower." },
                new Hotel { HotelId = 2, Name = "Old Port Suites", Location = "Montreal, QC", Address = "120 Rue de la Commune", StarRating = 3, PricePerNight = 159m, RoomsAvailable = 20, Amenities = "Free Wi-Fi,Breakfast,Kitchenette", Description = "Boutique suites in a restored building in Old Montreal." },
                new Hotel { HotelId = 3, Name = "Pacific Crest Hotel", Location = "Vancouver, BC", Address = "800 W Georgia St", StarRating = 5, PricePerNight = 329m, RoomsAvailable = 6, Amenities = "Free Wi-Fi,Pool,Spa,Gym,Restaurant", Description = "Luxury downtown stay with mountain and harbour views." },
                new Hotel { HotelId = 4, Name = "Prairie Lodge", Location = "Calgary, AB", Address = "55 9 Ave SE", StarRating = 3, PricePerNight = 139m, RoomsAvailable = 30, Amenities = "Free Wi-Fi,Parking,Breakfast", Description = "Comfortable base near the Stampede grounds." },
                new Hotel { HotelId = 5, Name = "Maple Leaf Budget Stay", Location = "Toronto, ON", Address = "410 Dundas St W", StarRating = 2, PricePerNight = 89m, RoomsAvailable = 15, Amenities = "Free Wi-Fi,Parking", Description = "Simple, affordable rooms close to transit." },
                new Hotel { HotelId = 6, Name = "Lakeview Grand", Location = "Toronto, ON", Address = "1 Front St E", StarRating = 5, PricePerNight = 299m, RoomsAvailable = 0, Amenities = "Free Wi-Fi,Pool,Spa,Gym,Parking", Description = "Grand historic hotel; currently sold out, useful for testing availability." }
            );
        }
    }
}