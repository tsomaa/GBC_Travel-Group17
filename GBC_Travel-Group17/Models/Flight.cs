using System.ComponentModel.DataAnnotations;

namespace GBC_Travel_Group17.Models;

public class Flight
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Airline { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Display(Name = "Flight Number")]
    public string FlightNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Origin { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Destination { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime DepartureTime { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime ArrivalTime { get; set; }

    [Required]
    [Range(0.01, 100000.00, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }

    [Required]
    [Range(0, 1000, ErrorMessage = "Seats available cannot be negative.")]
    public int SeatsAvailable { get; set; }
}