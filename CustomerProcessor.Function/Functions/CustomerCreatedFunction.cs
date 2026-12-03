using Azure.Messaging.ServiceBus;
using CustomerProcessor.Function.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace CustomerProcessor.Function.Functions
{
    public class CustomerCreatedFunction
    {
        private readonly ILogger<CustomerCreatedFunction>
            _logger;
        private readonly IHttpClientFactory
          _httpClientFactory; 

        public CustomerCreatedFunction(ILogger<CustomerCreatedFunction> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        [Function("CustomerCreatedFunction")]
        public async Task Run( [ServiceBusTrigger( "customer-created", Connection = "ServiceBusConnection")]
        ServiceBusReceivedMessage message)
        {
            var json = message.Body.ToString();

            var customer =JsonSerializer.Deserialize<CustomerCreatedEvent>(json);
            _logger.LogInformation("Customer Created Event Received: {Email}", customer?.Email);


            var request =   new CreateNotificationRequest{CustomerId = customer!.CustomerId, Email = customer.Email, Product =customer.Product};
            var client =_httpClientFactory.CreateClient();
            await client.PostAsJsonAsync("https://localhost:44355/api/notification", request);

            _logger.LogInformation( "Notification API called");

            

            await Task.CompletedTask;
        }
    }
}
