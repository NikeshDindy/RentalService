using Microsoft.EntityFrameworkCore;
using RentalService.Interface;
using RentalService.Models;
using RentalService.Repository;
using RentalService.Services;

namespace RentalService.Repositories
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
            private readonly AppDbContext _context;

            public PaymentRepository(AppDbContext context) : base(context)
            {
                _context = context;
            }

        public async Task<Payment?> GetWithRentalDetailsAsync(int id)
        {
            return await _context.Payments
                .Include(p => p.Rental)
                    .ThenInclude(r => r.Car)
                .Include(p => p.Rental)
                    .ThenInclude(r => r.Customer)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByRentalAsync(int rentalId)
            {
                return await _context.Payments
                                     .Where(p => p.RentalId == rentalId)
                                     .ToListAsync();
            }
    }
}
