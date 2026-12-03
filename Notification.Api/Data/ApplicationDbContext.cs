using Microsoft.EntityFrameworkCore;
using Notification.Api.Entities;

namespace Notification.Api.Data
{
    public class ApplicationDbContext
      : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext>
            options)
            : base(options)
        {
        }

        public DbSet<NotificationEntity>
            Notifications => Set<NotificationEntity>();
    }
}
