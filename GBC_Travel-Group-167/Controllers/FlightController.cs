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
        public async Task<IActionResult> Search(String from, String to, String searchString)
        {
            return View();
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