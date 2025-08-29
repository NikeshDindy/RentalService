using System.ComponentModel.DataAnnotations;

namespace RentalService.Models
{
    public class Car
    {
        public int Id { get; set; }


        [Required, StringLength(40)]
        public string Make { get; set; } = string.Empty;


        [Required, StringLength(40)]
        public string Model { get; set; } = string.Empty;


        [Range(1990, 2100)]
        public int Year { get; set; }


        [Required, StringLength(15)]
        public string LicensePlate { get; set; } = string.Empty;


        [Range(0, 100000)]
        public decimal DailyRate { get; set; }


        public bool IsAvailable { get; set; } = true;


        // Optional inventory control helpers
        public DateTime? NextServiceDate { get; set; }
        [StringLength(200)] public string? MaintenanceNotes { get; set; }


        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    }
}
