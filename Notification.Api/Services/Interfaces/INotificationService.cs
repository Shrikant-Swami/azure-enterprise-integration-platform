using Notification.Api.DTOs;
using Notification.Api.Entities;

namespace Notification.Api.Services.Interfaces
{

    public interface INotificationService
    {
        Task<NotificationEntity>
            SendNotificationAsync(
                CreateNotificationRequest request);
    }
}
