using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerProcessor.Function.Models
{
    public class CreateNotificationRequest
    {
        public Guid CustomerId { get; set; }

        public string Email { get; set; }
            = string.Empty;

        public string Product { get; set; }
            = string.Empty;
    }
}
