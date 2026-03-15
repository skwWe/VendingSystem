namespace Vending.Domain.Entities;

public class MachineType
{
    public short MachineTypeId { get; set; }
    public string TypeName { get; set; } = string.Empty;

    public ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}