using Customer.Api.DTOs;
using Customer.Api.Entities;

namespace Customer.Api.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerEntity> CreateAsync(CreateCustomerRequest request);
        Task<List<CustomerEntity>> GetAllAsync();

        Task<CustomerEntity?> GetByIdAsync(Guid id);
    }
}
