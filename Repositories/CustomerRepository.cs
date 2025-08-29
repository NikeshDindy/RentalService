using Microsoft.EntityFrameworkCore;
using RentalService.Interface;
using RentalService.Models;
using RentalService.Repository;
using RentalService.Services;

namespace RentalService.Repositories
{
    public class CustomerRepository : Repository<Customer> , ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Customer?> GetByLicenseNumberAsync(string licenseNumber)
        {
           return await _context.Customers.FirstOrDefaultAsync(x => x.LicenseNumber == licenseNumber);
        }

    }
}
