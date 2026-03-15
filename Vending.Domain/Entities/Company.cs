namespace Vending.Domain.Entities;

public class Company
{
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}