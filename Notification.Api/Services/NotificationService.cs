using Notification.Api.DTOs;
using Notification.Api.Entities;
using Notification.Api.Repositories.Interfaces;
using Notification.Api.Services.Interfaces;

namespace Notification.Api.Services
{
    public class NotificationService
      : INotificationService
    {
        private readonly
            INotificationRepository _repository;

        public NotificationService(
            INotificationRepository repository)
        {
            _repository = repository;
        }

        public async Task<NotificationEntity>
            SendNotificationAsync(
                CreateNotificationRequest request)
        {
            var notification =
                new NotificationEntity
                {
                    NotificationId =
                        Guid.NewGuid(),

                    CustomerId =
                        request.CustomerId,

                    Email =
                        request.Email,

                    Product =
                        request.Product,

                    Status =
                        "Notification Sent",

                    CreatedOn =
                        DateTime.UtcNow
                };

            return await
                _repository.CreateAsync(
                    notification);
        }
    }
}
