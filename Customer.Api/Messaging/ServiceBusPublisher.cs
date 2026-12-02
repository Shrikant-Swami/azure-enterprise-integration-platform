using Azure.Messaging.ServiceBus;
using System.Text.Json;

namespace Customer.Api.Messaging
{

    public class ServiceBusPublisher : IServiceBusPublisher
    {
        private readonly IConfiguration
            _configuration;

        public ServiceBusPublisher( IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task PublishAsync<T>(
            T message)
        {
            var connectionString = _configuration["ServiceBus:ConnectionString"];

            var queueName =_configuration["ServiceBus:QueueName"];

            await using var client = new ServiceBusClient(connectionString);

            ServiceBusSender sender = client.CreateSender( queueName);

            string json = JsonSerializer.Serialize(message);

            await sender.SendMessageAsync( new ServiceBusMessage(json));
        }
    }

}
