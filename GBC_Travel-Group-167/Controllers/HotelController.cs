using GBC_Travel_Group_167.Models;
using GBC_Travel_Group_167.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_167.Controllers
{
    public class HotelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
            //return RedirectToAction(nameof(Search));
        }
        public async Task<IActionResult> Search(HotelSearchViewModel vm)
        {
            if (vm.Rooms < 1) vm.Rooms = 1;

            if (vm.MinPrice.HasValue && vm.MaxPrice.HasValue && vm.MinPrice > vm.MaxPrice)
                (vm.MinPrice, vm.MaxPrice) = (vm.MaxPrice, vm.MinPrice);

            IQueryable<Hotel> query = _context.Hotels.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(vm.Location))
            {
                var loc = vm.Location.Trim();
                query = query.Where(h => h.Location.Contains(loc) || h.Name.Contains(loc));
            }
            if (vm.MinStars.HasValue)
                query = query.Where(h => h.StarRating >= vm.MinStars.Value);
            query = query.Where(h => h.RoomsAvailable >= vm.Rooms);
            if (vm.MinPrice.HasValue)
                query = query.Where(h => h.PricePerNight >= vm.MinPrice.Value);
            if (vm.MaxPrice.HasValue)
                query = query.Where(h => h.PricePerNight <= vm.MaxPrice.Value);
            query = vm.Sort switch
            {
                "price_desc" => query.OrderByDescending(h => h.PricePerNight),
                "stars_desc" => query.OrderByDescending(h => h.StarRating).ThenBy(h => h.PricePerNight),
                "name"       => query.OrderBy(h => h.Name),
                _            => query.OrderBy(h => h.PricePerNight)
            };

            vm.Results = await query.ToListAsync();
            return View(vm);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var hotel = await _context.Hotels
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HotelId == id);

            if (hotel == null) return NotFound();

            return View(hotel);
        }
    }
}