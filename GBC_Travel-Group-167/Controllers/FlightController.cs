using System.Runtime.InteropServices.JavaScript;
using GBC_Travel_Group_167.Models;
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
        [HttpGet]
        public async Task<IActionResult> GeneralSearch(string fromString, string toString, DateTime? dateDate)
        {
            var flightQuery = _context.Flights.AsQueryable();

            if (!string.IsNullOrEmpty(fromString))
            {
                flightQuery = flightQuery.Where(p => p.Origin.ToLower().Contains(fromString.ToLower()));
            }

            if (!string.IsNullOrEmpty(toString))
            {
                flightQuery = flightQuery.Where(p => p.Destination.ToLower().Contains(toString.ToLower()));
            }

            // Now dateDate is a true C# DateTime, so .Date will work without errors!
            if (dateDate.HasValue)
            {
                flightQuery = flightQuery.Where(p => p.DepartureTime.Date == dateDate.Value.Date);
            }

            var results = await flightQuery.ToListAsync();
            return View(results);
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
        
        // filter needs to be fixed
        public IActionResult Filter(decimal?min, decimal?max)
        {
            var filters = _context.Flights.AsQueryable();
            if (min.HasValue)
            {
                filters=filters.Where(f=>f.Price >= min.Value);
            }

            if (max.HasValue)
            {
                filters=filters.Where(f=>f.Price <= max.Value); 
            }
            return View("Index", filters.ToList());
        }
        
    }
}