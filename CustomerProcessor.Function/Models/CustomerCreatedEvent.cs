using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerProcessor.Function.Models
{
    public class CustomerCreatedEvent
    {
        public Guid CustomerId { get; set; }

        public string Name { get; set; }
            = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public string Product { get; set; }
            = string.Empty;

        public DateTime CreatedOn { get; set; }
    }
}
