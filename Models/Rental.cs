using RentalService.Enums;
using System.ComponentModel.DataAnnotations;

namespace RentalService.Models
{
    public class Rental
    {
        public int Id { get; set; }


        [Required]
        public int CarId { get; set; }
        public Car? Car { get; set; } 


        [Required]
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; } 


        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }


        [Range(0, 10_000_000)]
        public decimal TotalCost { get; set; }


        public RentalStatus Status { get; set; } = RentalStatus.Booked;


        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
