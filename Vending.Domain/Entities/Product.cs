namespace Vending.Domain.Entities;

public class Product
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}