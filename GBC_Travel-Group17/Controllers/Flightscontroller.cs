using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GBC_Travel_Group17.Data;

namespace GBC_Travel_Group17.Controllers
{
    public class FlightsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FlightsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Search(
            string? origin,
            string? destination,
            DateTime? departure,
            decimal? minPrice,
            decimal? maxPrice)
        {
            ViewBag.Origin =  origin;
            ViewBag.Destination = destination;
            ViewBag.Departure = departure;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            
            var flights = _context.Flights.AsQueryable();

            if (!string.IsNullOrWhiteSpace(origin))
            {
                var searchOrigin = origin.Trim().ToLower();
                flights = flights.Where(f => f.Origin.ToLower().Contains(searchOrigin));
            }

            if (!string.IsNullOrWhiteSpace(destination))
            {
                var searchDestination = destination.Trim().ToLower();
                flights = flights.Where(f => f.Destination.ToLower().Contains(searchDestination));
            }

            if (departure.HasValue)
            {
                var start = departure.Value.Date;
                var end = departure.Value.Date.AddDays(1);
                
                flights = flights.Where(f => f.DepartureTime >= start && f.DepartureTime < end);
            }
            
            if (minPrice.HasValue) 
            {
                flights = flights.Where(f => f.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                flights = flights.Where(f => f.Price <= maxPrice.Value);
            }
            
            var results = await flights.ToListAsync();

            return View(results);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var flight = await _context.Flights.FirstOrDefaultAsync(m => m.Id == id);
            
            if (flight == null) return NotFound();

            return View(flight);
        }
    }
}
