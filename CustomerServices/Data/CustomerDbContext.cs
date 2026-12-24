using CustomerServices.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerServices.Data
{
    public class CustomerDbContext : DbContext
    {
        public CustomerDbContext(
            DbContextOptions<CustomerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
            = null!;
    }
}