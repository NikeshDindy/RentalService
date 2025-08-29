using Microsoft.EntityFrameworkCore;
using RentalService.Interface;
using RentalService.Models;
using RentalService.Repository;
using RentalService.Services;

namespace RentalService.Repositories
{
    public class RentalRepository : Repository<Rental>, IRentalRepository
    {
        private readonly AppDbContext _context;

        public RentalRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Rental>> GetAllWithDetailsAsync()
        {
            return await _context.Rentals
                                 .Include(r => r.Car)
                                 .Include(r => r.Customer)
                                 .ToListAsync();
        }


        public async Task<IEnumerable<Rental>> GetRentalsByCustomerAsync(int customerId)
        {
            return await _context.Rentals
                                 .Include(r => r.Car)
                                 .Include(r => r.Payments)
                                 .Where(r => r.CustomerId == customerId)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<Rental>> GetRentalsByCarAsync(int carId)
        {
            return await _context.Rentals
                                 .Include(r => r.Customer)
                                 .Include(r => r.Payments)
                                 .Where(r => r.CarId == carId)
                                 .ToListAsync();
        }
    }
}
