using Customer.Api.DTOs;
using Customer.Api.Entities;
using Customer.Api.Events;
using Customer.Api.Messaging;
using Customer.Api.Repositories.Interfaces;
using Customer.Api.Services.Interfaces;

namespace Customer.Api.Services
{
    public class CustomerService:ICustomerService
    {
        private readonly ICustomerRepository _repository; 
        private readonly ILogger<CustomerService> _logger;
        private readonly IServiceBusPublisher    _publisher;

        public CustomerService( ICustomerRepository repository,ILogger<CustomerService> logger,IServiceBusPublisher publisher)
        {
            _repository = repository;
            _logger = logger;
            _publisher = publisher;
        }

        public async Task<CustomerEntity> CreateAsync( CreateCustomerRequest request)
        {

            try
            {
                var customer = new CustomerEntity
                {
                    CustomerId = Guid.NewGuid(),
                    Name = request.Name,
                    Email = request.Email,
                    Product = request.Product,
                    Status = "Created",
                    CreatedOn = DateTime.UtcNow
                };
                var savedCustomer =  await _repository.CreateAsync(customer);
                var customerEvent =new CustomerCreatedEvent
                {CustomerId = savedCustomer.CustomerId, Name = savedCustomer.Name, Email =savedCustomer.Email,Product =savedCustomer.Product, CreatedOn =savedCustomer.CreatedOn};
                await _publisher.PublishAsync(customerEvent);


                //return await _repository.CreateAsync(customer);
                _logger.LogInformation("Creating new customer.");

                return savedCustomer;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating customer.");
                throw new Exception("Service failure"); 
            }
           

        }

        public async Task<List<CustomerEntity>> GetAllAsync()
        {          
            return await _repository.GetAllAsync();
        }

        public async Task<CustomerEntity?> GetByIdAsync(Guid id)
        {          
            return await _repository.GetByIdAsync(id);
        }
    }
}
