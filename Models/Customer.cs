using System.ComponentModel.DataAnnotations;

namespace RentalService.Models
{
    public class Customer
    {
        public int Id { get; set; }


        [Required, StringLength(80)]
        public string Name { get; set; } = string.Empty;


        [EmailAddress, StringLength(120)]
        public string? Email { get; set; }


        [Phone, StringLength(20)]
        public string? Phone { get; set; }


        [Required, StringLength(30)]
        public string LicenseNumber { get; set; } = string.Empty;


        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    }
}
