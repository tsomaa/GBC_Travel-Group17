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
            new Flight { Id = 1, Airline = "Delta Air Lines", FlightNumber = "DL102", Origin = "Toronto", Destination = "Miami", Price = 299.99m, DepartureTime = DateTime.Now.AddDays(5), ArrivalTime = DateTime.Now.AddDays(5).AddHours(4), SeatsAvailable = 14 },
            new Flight { Id = 2, Airline = "United Airlines", FlightNumber = "UA442", Origin = "Vancouver", Destination = "Los Angeles", Price = 189.50m, DepartureTime = DateTime.Now.AddDays(3), ArrivalTime = DateTime.Now.AddDays(3).AddHours(3), SeatsAvailable = 45 },
            new Flight { Id = 3, Airline = "American Airlines", FlightNumber = "AA912", Origin = "New York", Destination = "London", Price = 540.00m, DepartureTime = DateTime.Now.AddDays(7), ArrivalTime = DateTime.Now.AddDays(7).AddHours(7), SeatsAvailable = 0 },
            new Flight { Id = 4, Airline = "JetBlue", FlightNumber = "B621", Origin = "Boston", Destination = "Orlando", Price = 150.00m, DepartureTime = DateTime.Now.AddDays(10), ArrivalTime = DateTime.Now.AddDays(10).AddHours(3), SeatsAvailable = 88 },
            new Flight { Id = 5, Airline = "Air Canada", FlightNumber = "AC150", Origin = "Montreal", Destination = "Paris", Price = 610.75m, DepartureTime = DateTime.Now.AddDays(12), ArrivalTime = DateTime.Now.AddDays(12).AddHours(7), SeatsAvailable = 3 }
        );
        
        modelBuilder.Entity<Hotel>().HasData(
            new Hotel { Id = 1, Name = "Grand Plaza Resort", Location = "Miami, FL", StarRating = 5, PricePerNight = 199.99m, RoomsAvailable = 12, Amenities = "Pool, Spa, Beach Front, Free WiFi" },
            new Hotel { Id = 2, Name = "Sunset Stay Inn", Location = "Los Angeles, CA", StarRating = 3, PricePerNight = 89.50m, RoomsAvailable = 25, Amenities = "Free Parking, Complimentary Breakfast" },
            new Hotel { Id = 3, Name = "The Luxe Oasis", Location = "New York, NY", StarRating = 5, PricePerNight = 450.00m, RoomsAvailable = 5, Amenities = "Gym, Rooftop Bar, Concierge" },
            new Hotel { Id = 4, Name = "Alpine Lodge", Location = "Denver, CO", StarRating = 4, PricePerNight = 125.00m, RoomsAvailable = 0, Amenities = "Fireplace, Ski Shuttle, Hot Tub" },
            new Hotel { Id = 5, Name = "Urban Eco Suite", Location = "Austin, TX", StarRating = 4, PricePerNight = 160.00m, RoomsAvailable = 8, Amenities = "Pet Friendly, Kitchenette, Bike Rentals" }
        );
    }
}
