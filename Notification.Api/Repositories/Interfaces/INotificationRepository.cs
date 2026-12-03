using Notification.Api.Entities;

namespace Notification.Api.Repositories.Interfaces
{
    public interface INotificationRepository
    {
        Task<NotificationEntity>
            CreateAsync(
                NotificationEntity notification);
    }
}
