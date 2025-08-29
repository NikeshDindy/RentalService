using RentalService.Enums;
using System.ComponentModel.DataAnnotations;

namespace RentalService.Models
{
    public class Payment
    {
        public int Id { get; set; }


        [Required]
        public int RentalId { get; set; }
        public Rental? Rental { get; set; }


        [Range(0, 10_000_000)]
        public decimal Amount { get; set; }


        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;


        public PaymentMethod Method { get; set; } = PaymentMethod.Cash;
    }
}
