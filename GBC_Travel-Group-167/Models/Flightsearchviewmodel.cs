using GBC_Travel_Group_167.Models;

namespace GBC_Travel_Group_167.ViewModels
{
    public class FlightSearchViewModel
    {
        public string? From { get; set; }
        public string? To { get; set; }
        public DateTime? Date { get; set; }
        public int Passengers { get; set; } = 1;
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public List<string> Airlines { get; set; } = new();
        public string Sort { get; set; } = "price_asc";
        public List<string> AvailableAirlines { get; set; } = new();
        public List<Flight> Results { get; set; } = new();
    }
}