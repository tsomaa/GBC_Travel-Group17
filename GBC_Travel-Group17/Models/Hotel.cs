using System.ComponentModel.DataAnnotations;

namespace GBC_Travel_Group17.Models;

public class Hotel
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100, ErrorMessage = "City name cannot exceed 100 characters.")]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(100, ErrorMessage = "Country name cannot exceed 100 characters.")]
    public string Country { get; set; } = string.Empty;

    [Required]
    [Range(1, 5, ErrorMessage = "Star rating must be between 1 and 5.")]
    public int StarRating { get; set; }

    [Required]
    [Range(0.01, 100000.00, ErrorMessage = "Price per night must be greater than zero.")]
    public decimal PricePerNight { get; set; }

    [Required]
    [Range(0, 5000, ErrorMessage = "Rooms available cannot be negative.")]
    public int RoomsAvailable { get; set; }

    [Required]
    public string Amenities { get; set; } = string.Empty;
}