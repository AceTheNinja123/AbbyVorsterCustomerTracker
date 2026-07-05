using AbbyVorsterCustomerTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace AbbyVorsterCustomerTracker.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
                entity.Property(e => e.TelephoneNumber).HasMaxLength(50);
                entity.Property(e => e.ContactPersonName).HasMaxLength(200);
                entity.Property(e => e.ContactPersonEmail).HasMaxLength(200);
                entity.Property(e => e.VatNumber).HasMaxLength(100);
            });
        }
    }
}
