namespace Vending.Domain.Entities;

public class MaintenanceRecord
{
    public Guid MaintenanceId { get; set; }
    public Guid MachineId { get; set; }
    public Guid PerformerUserId { get; set; }
    public DateTime ServiceDate { get; set; }
    public string WorkDescription { get; set; } = string.Empty;
    public string? Problems { get; set; }

    public VendingMachine? Machine { get; set; }
    public User? PerformerUser { get; set; }
}