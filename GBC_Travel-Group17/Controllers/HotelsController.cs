using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GBC_Travel_Group17.Data;

namespace GBC_Travel_Group17.Controllers
{
    public class HotelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Search(
            string? location,
            int? minStars,
            int? rooms,
            decimal? minPrice,
            decimal? maxPrice)
        {
            ViewBag.Location = location;
            ViewBag.MinStars = minStars;
            ViewBag.Rooms = rooms;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            
            var hotels = _context.Hotels.AsQueryable();

            if (!string.IsNullOrWhiteSpace(location))
            {
                var searchLocation = location.ToLower();
                
                hotels = hotels.Where(h => h.City.ToLower().Contains(searchLocation) || 
                                           h.Country.ToLower().Contains(searchLocation));
            }

            if (minStars.HasValue)
            {
                hotels = hotels.Where(h => h.StarRating >= minStars.Value);
            }

            if (rooms.HasValue)
            {
                hotels = hotels.Where(h => h.RoomsAvailable >= rooms.Value);
            }
            
            if (minPrice.HasValue) 
            {
                hotels = hotels.Where(f => f.PricePerNight >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                hotels = hotels.Where(f => f.PricePerNight <= maxPrice.Value);
            }
            
            var results = await hotels.ToListAsync();

            return View(results);
        }
        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var hotel = await _context.Hotels.FirstOrDefaultAsync(m => m.Id == id);
            
            if (hotel == null) return NotFound();

            return View(hotel);
        }
    }
}
