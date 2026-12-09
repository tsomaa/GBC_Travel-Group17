using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GBC_Travel_Group17.Data;
using GBC_Travel_Group17.Models;

namespace GBC_Travel_Group17.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string serviceType, 
            string origin, string destination, DateTime? departureDate, string flightSort, decimal? maxFlightPrice,
            string location, int? minStars, int? roomsNeeded, string hotelSort, decimal? maxHotelPrice)
        {
            ViewBag.ActiveTab = string.IsNullOrEmpty(serviceType) ? "flights" : serviceType;
            
            var flightsQuery = _context.Flights.AsQueryable();

            if (!string.IsNullOrEmpty(origin))
                flightsQuery = flightsQuery.Where(f => f.Origin.Contains(origin));
            
            if (!string.IsNullOrEmpty(destination))
                flightsQuery = flightsQuery.Where(f => f.Destination.Contains(destination));
            
            if (departureDate.HasValue)
            { 
                var startOfDay = departureDate.Value.Date;
                var endOfDay = startOfDay.AddDays(1).AddTicks(-1);
                flightsQuery = flightsQuery.Where(f => f.DepartureTime >= startOfDay && f.DepartureTime <= endOfDay);
            }


            if (maxFlightPrice.HasValue)
                flightsQuery = flightsQuery.Where(f => f.Price <= maxFlightPrice.Value);

            flightsQuery = flightSort == "price_desc" 
                ? flightsQuery.OrderByDescending(f => f.Price) 
                : flightsQuery.OrderBy(f => f.Price);
            
            var hotelsQuery = _context.Hotels.AsQueryable();

            if (!string.IsNullOrEmpty(location))
            {
                var searchLocation = location.ToLower();
                
                hotelsQuery = hotelsQuery.Where(h => h.City.ToLower().Contains(searchLocation) || 
                                                     h.Country.ToLower().Contains(searchLocation));
            }
            
            if (minStars.HasValue)
                hotelsQuery = hotelsQuery.Where(h => h.StarRating >= minStars.Value);
            
            if (roomsNeeded.HasValue)
                hotelsQuery = hotelsQuery.Where(h => h.RoomsAvailable >= roomsNeeded.Value);

            if (maxHotelPrice.HasValue)
                hotelsQuery = hotelsQuery.Where(h => h.PricePerNight <= maxHotelPrice.Value);

            hotelsQuery = hotelSort == "price_desc" 
                ? hotelsQuery.OrderByDescending(h => h.PricePerNight) 
                : hotelsQuery.OrderBy(h => h.PricePerNight);

            ViewBag.Flights = await flightsQuery.ToListAsync();
            ViewBag.Hotels = await hotelsQuery.ToListAsync();
            
            ViewBag.Origin = origin; ViewBag.Destination = destination; ViewBag.DepartureDate = departureDate?.ToString("yyyy-MM-dd");
            ViewBag.Location = location; ViewBag.MinStars = minStars; ViewBag.RoomsNeeded = roomsNeeded;
            ViewBag.FlightSort = flightSort; ViewBag.HotelSort = hotelSort;
            ViewBag.MaxFlightPrice = maxFlightPrice; ViewBag.MaxHotelPrice = maxHotelPrice;

            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
