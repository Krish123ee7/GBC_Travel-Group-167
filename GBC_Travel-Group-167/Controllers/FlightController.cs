using GBC_Travel_Group_167.Models;
using GBC_Travel_Group_167.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_167.Controllers
{
    public class FlightController : Controller
    {
        private readonly ApplicationDbContext _context;
        public FlightController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var flight = _context.Flights.ToList(); 
            return View(flight);// need this 
            // return RedirectToAction(nameof(Search));
        }
        public async Task<IActionResult> Search(FlightSearchViewModel vm)
        {
            if (vm.Passengers < 1) vm.Passengers = 1;
            if (vm.MinPrice.HasValue && vm.MaxPrice.HasValue && vm.MinPrice > vm.MaxPrice)
                (vm.MinPrice, vm.MaxPrice) = (vm.MaxPrice, vm.MinPrice);

            IQueryable<Flight> query = _context.Flights.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(vm.From))
            {
                var from = vm.From.Trim();
                query = query.Where(f => f.Origin.Contains(from));
            }
            if (!string.IsNullOrWhiteSpace(vm.To))
            {
                var to = vm.To.Trim();
                query = query.Where(f => f.Destination.Contains(to));
            }
            if (vm.Date.HasValue)
            {
                var start = vm.Date.Value.Date;
                var end = start.AddDays(1);
                query = query.Where(f => f.DepartureTime >= start && f.DepartureTime < end);
            }
            query = query.Where(f => f.SeatsAvailable >= vm.Passengers);
            if (vm.MinPrice.HasValue)
                query = query.Where(f => f.Price >= vm.MinPrice.Value);
            if (vm.MaxPrice.HasValue)
                query = query.Where(f => f.Price <= vm.MaxPrice.Value);
            if (vm.Airlines.Any())
                query = query.Where(f => vm.Airlines.Contains(f.Airline));
            query = vm.Sort switch
            {
                "price_desc" => query.OrderByDescending(f => f.Price),
                "departure"  => query.OrderBy(f => f.DepartureTime),
                "duration"   => query.OrderBy(f => f.ArrivalTime - f.DepartureTime),
                _            => query.OrderBy(f => f.Price)
            };

            vm.Results = await query.ToListAsync();
            vm.AvailableAirlines = await _context.Flights
                .Select(f => f.Airline).Distinct().OrderBy(a => a).ToListAsync();

            return View(vm);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var flight = await _context.Flights
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FlightId == id);

            if (flight == null) return NotFound();

            return View(flight);
        }
    }
}