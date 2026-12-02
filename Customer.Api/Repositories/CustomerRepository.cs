using Customer.Api.Data;
using Customer.Api.Entities;
using Customer.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Customer.Api.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _db;

        public CustomerRepository(
            ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<CustomerEntity> CreateAsync(
            CustomerEntity customer)
        {
            _db.Customers.Add(customer);

            await _db.SaveChangesAsync();

            return customer;
        }

        public async Task<List<CustomerEntity>> GetAllAsync()
        {
            return await _db.Customers.ToListAsync();
        }

        public async Task<CustomerEntity?> GetByIdAsync(Guid id)
        {
            return await _db.Customers.FirstOrDefaultAsync(x =>x.CustomerId == id);
        }
    }
}
