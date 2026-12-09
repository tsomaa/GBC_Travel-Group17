using Microsoft.EntityFrameworkCore;
using GBC_Travel_Group17.Models;

namespace GBC_Travel_Group17.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Flight> Flights { get; set; }
    public DbSet<Hotel> Hotels { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Flight>().HasData(
            new Flight { Id = 1, Airline = "Air Mauritius", FlightNumber = "MK201", Origin = "Toronto", Destination = "Mauritius", Price = 1450.00m, DepartureTime = DateTime.Now.AddDays(5), ArrivalTime = DateTime.Now.AddDays(6), SeatsAvailable = 14 },
            new Flight { Id = 2, Airline = "Emirates", FlightNumber = "EK701", Origin = "Toronto", Destination = "Mauritius", Price = 1750.50m, DepartureTime = DateTime.Now.AddDays(7), ArrivalTime = DateTime.Now.AddDays(8), SeatsAvailable = 8 },
            new Flight { Id = 3, Airline = "Lao Airlines", FlightNumber = "QV102", Origin = "Vancouver", Destination = "Laos", Price = 1120.00m, DepartureTime = DateTime.Now.AddDays(3), ArrivalTime = DateTime.Now.AddDays(4), SeatsAvailable = 22 },
            new Flight { Id = 4, Airline = "Thai Airways", FlightNumber = "TG574", Origin = "Toronto", Destination = "Laos", Price = 1299.99m, DepartureTime = DateTime.Now.AddDays(4), ArrivalTime = DateTime.Now.AddDays(5), SeatsAvailable = 5 },
            new Flight { Id = 5, Airline = "Philippine Airlines", FlightNumber = "PR118", Origin = "Vancouver", Destination = "Philippines", Price = 980.00m, DepartureTime = DateTime.Now.AddDays(2), ArrivalTime = DateTime.Now.AddDays(3), SeatsAvailable = 45 },
            new Flight { Id = 6, Airline = "Cebu Pacific", FlightNumber = "5J571", Origin = "Toronto", Destination = "Philippines", Price = 840.75m, DepartureTime = DateTime.Now.AddDays(6), ArrivalTime = DateTime.Now.AddDays(7), SeatsAvailable = 60 },
            new Flight { Id = 7, Airline = "Singapore Airlines", FlightNumber = "SQ802", Origin = "Vancouver", Destination = "Philippines", Price = 1050.00m, DepartureTime = DateTime.Now.AddDays(8), ArrivalTime = DateTime.Now.AddDays(9), SeatsAvailable = 15 },
            
            new Flight { Id = 8, Airline = "Spirit", FlightNumber = "SP001", Origin = "Toronto", Destination = "New York", Price = 512.00m, DepartureTime = DateTime.Now.AddDays(5).AddHours(2).AddMinutes(30), ArrivalTime = DateTime.Now.AddDays(5).AddHours(3).AddMinutes(45), SeatsAvailable = 65},
            new Flight { Id = 9, Airline = "WestJet", FlightNumber = "WJ234", Origin = "Toronto", Destination = "New York", Price = 500.00m, DepartureTime = DateTime.Now.AddDays(5).AddHours(2).AddMinutes(30), ArrivalTime = DateTime.Now.AddDays(5).AddHours(3).AddMinutes(50), SeatsAvailable = 40}
        );
        
        modelBuilder.Entity<Hotel>().HasData(
            new Hotel { Id = 1, Name = "Grand Baie Luxury Resort & Spa", City = "Grand Baie", Country = "Mauritius", StarRating = 5, PricePerNight = 320.00m, RoomsAvailable = 12, Amenities = "Infinity Pool, Beach Front, Spa, Free WiFi" },
            new Hotel { Id = 2, Name = "Coin de Mire Eco-Lodge", City = "Grand Baie", Country = "Mauritius", StarRating = 3, PricePerNight = 110.00m, RoomsAvailable = 18, Amenities = "Tropical Garden, Free Parking, Pool" },
            new Hotel { Id = 3, Name = "Mekong Oasis Heritage Inn", City = "Luang Prabang", Country = "Laos", StarRating = 4, PricePerNight = 115.00m, RoomsAvailable = 25, Amenities = "Free Breakfast, Bicycle Rentals, Garden" },
            new Hotel { Id = 4, Name = "Luang Prabang Sanctuary Hotel", City = "Luang Prabang", Country = "Laos", StarRating = 5, PricePerNight = 210.00m, RoomsAvailable = 6, Amenities = "Boutique Spa, Library, Restaurant, Swim-up Bar" },
            new Hotel { Id = 5, Name = "Palawan Paradise Island Villas", City = "Palawan", Country = "Philippines", StarRating = 5, PricePerNight = 245.50m, RoomsAvailable = 5, Amenities = "Private Beach, Scuba Gear, Rooftop Bar" }
        );
    }
}
