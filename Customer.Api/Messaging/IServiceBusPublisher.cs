namespace Customer.Api.Messaging
{
    public interface IServiceBusPublisher
    {
        Task PublishAsync<T>(T message);
    }
}
