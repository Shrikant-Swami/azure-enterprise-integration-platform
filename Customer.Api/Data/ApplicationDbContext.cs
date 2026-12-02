using Microsoft.EntityFrameworkCore;
using Customer.Api.Entities;

namespace Customer.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<CustomerEntity> Customers { get; set; }
    }
}
