namespace Vending.Domain.Entities;

public class MachineStatus
{
    public short StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;

    public ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}