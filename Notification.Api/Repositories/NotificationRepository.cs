using Notification.Api.Data;
using Notification.Api.Entities;
using Notification.Api.Repositories.Interfaces;

namespace Notification.Api.Repositories
{
    public class NotificationRepository
        : INotificationRepository
    {
        private readonly ApplicationDbContext _db;

        public NotificationRepository(
            ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<NotificationEntity>
            CreateAsync(
                NotificationEntity notification)
        {
            _db.Notifications.Add(
                notification);

            await _db.SaveChangesAsync();

            return notification;
        }
    }

}
