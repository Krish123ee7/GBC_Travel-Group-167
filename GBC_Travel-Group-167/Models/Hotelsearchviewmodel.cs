using GBC_Travel_Group_167.Models;

namespace GBC_Travel_Group_167.ViewModels
{
    public class HotelSearchViewModel
    {
        public string? Location { get; set; }
        public int? MinStars { get; set; }
        public int Rooms { get; set; } = 1;
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string Sort { get; set; } = "price_asc";
        public List<Hotel> Results { get; set; } = new();
    }
}