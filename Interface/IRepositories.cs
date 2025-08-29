using RentalService.Models;
using System.Linq.Expressions;

namespace RentalService.Interface
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }


    public interface ICarRepository : IRepository<Car>
    {
        Task<IEnumerable<Car>> GetAvailableCarsAsync();
    }

    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<Customer?> GetByLicenseNumberAsync(string licenseNumber);
    }

    public interface IRentalRepository : IRepository<Rental>
    {
        Task<IEnumerable<Rental>> GetAllWithDetailsAsync();
        Task<IEnumerable<Rental>> GetRentalsByCustomerAsync(int customerId);
        Task<IEnumerable<Rental>> GetRentalsByCarAsync(int carId);
    }

    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<Payment?> GetWithRentalDetailsAsync(int id);
        Task<IEnumerable<Payment>> GetPaymentsByRentalAsync(int rentalId);
    }
}
