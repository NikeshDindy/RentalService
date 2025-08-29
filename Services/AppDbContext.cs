using Microsoft.EntityFrameworkCore;
using RentalService.Models;

namespace RentalService.Services
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Car> Cars => Set<Car>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Rental> Rentals => Set<Rental>();
        public DbSet<Payment> Payments => Set<Payment>();


        // Relationships
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //indexes
            modelBuilder.Entity<Car>()
                .HasIndex(c => c.LicensePlate)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.LicenseNumber)
                .IsUnique();

            // Customer → Rentals (cascade delete)
            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Rentals)
                .WithOne(r => r.Customer)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Rental → Car (restrict delete)
            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Car)
                .WithMany(c => c.Rentals)
                .HasForeignKey(r => r.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            // Payment → Rental (cascade delete)
            modelBuilder.Entity<Payment>()
               .HasOne(p => p.Rental)
               .WithMany(r => r.Payments)
               .HasForeignKey(p => p.RentalId)
               .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
