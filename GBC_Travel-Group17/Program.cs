using Microsoft.EntityFrameworkCore;
using GBC_Travel_Group17.Data;
using GBC_Travel_Group17.Models; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("GBC_Travel_MemoryDb"));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    context.Database.EnsureCreated();

    if (!context.Flights.Any())
    {
        context.Flights.AddRange(
            new Flight { Airline = "Air Canada", FlightNumber = "AC101", Origin = "Toronto", Destination = "Vancouver", DepartureTime = DateTime.Now.AddDays(2), ArrivalTime = DateTime.Now.AddDays(2).AddHours(5), Price = 350.00m, SeatsAvailable = 12 },
            new Flight { Airline = "WestJet", FlightNumber = "WS234", Origin = "Toronto", Destination = "Vancouver", DepartureTime = DateTime.Now.AddDays(3), ArrivalTime = DateTime.Now.AddDays(3).AddHours(5), Price = 280.00m, SeatsAvailable = 4 },
            new Flight { Airline = "Flair Airlines", FlightNumber = "F8502", Origin = "Toronto", Destination = "Calgary", DepartureTime = DateTime.Now.AddDays(1), ArrivalTime = DateTime.Now.AddDays(1).AddHours(4), Price = 120.00m, SeatsAvailable = 45 }
        );
    }

    if (!context.Hotels.Any())
    {
        context.Hotels.AddRange(
            new Hotel { Name = "The Grand Horizon Resort", City = "Vancouver", Country = "Canada", StarRating = 5, PricePerNight = 250.00m, RoomsAvailable = 5, Amenities = "Pool, Spa, Free Wi-Fi, Gym" },
            new Hotel { Name = "Budget Inn & Suites", City = "Vancouver", Country = "Canada", StarRating = 3, PricePerNight = 95.00m, RoomsAvailable = 20, Amenities = "Free Breakfast, Parking" },
            new Hotel { Name = "Rocky Mountain Lodge", City = "Calgary", Country = "Canada", StarRating = 4, PricePerNight = 160.00m, RoomsAvailable = 2, Amenities = "Hot Tub, Fireplace, Pet Friendly" }
        );
    }

    context.SaveChanges();
}

app.Run();


 
