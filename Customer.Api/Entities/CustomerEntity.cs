namespace Customer.Api.Entities;

using System.ComponentModel.DataAnnotations;
public class CustomerEntity
{
    [Key]
    public Guid CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Product { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}