using Microsoft.EntityFrameworkCore;
using RentalService.Interface;
using RentalService.Models;
using RentalService.Repository;
using RentalService.Services;
using System.Reflection.Metadata.Ecma335;

namespace RentalService.Repositories
{
    public class CarRepository : Repository<Car>, ICarRepository
    {
        private readonly AppDbContext _context;

        public CarRepository(AppDbContext context): base(context) 
        {
            _context = context;
        }

        public async Task<IEnumerable<Car>> GetAvailableCarsAsync()
        {
            return await _context.Cars.Where(x => x.IsAvailable).ToListAsync();
        }
    }
}
