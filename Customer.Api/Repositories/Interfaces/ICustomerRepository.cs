using Customer.Api.Entities;

namespace Customer.Api.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<CustomerEntity> CreateAsync(CustomerEntity customer);
        Task<List<CustomerEntity>> GetAllAsync();
        Task<CustomerEntity?> GetByIdAsync(Guid id);
    }
}
