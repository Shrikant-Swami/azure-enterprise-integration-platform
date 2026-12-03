using System.ComponentModel.DataAnnotations;

namespace Notification.Api.Entities
{
    public class NotificationEntity
    {
        [Key]
        public Guid NotificationId { get; set; }

        public Guid CustomerId { get; set; }

        public string Email { get; set; }
            = string.Empty;

        public string Product { get; set; }
            = string.Empty;

        public string Status { get; set; }
            = string.Empty;

        public DateTime CreatedOn { get; set; }
    }
}
