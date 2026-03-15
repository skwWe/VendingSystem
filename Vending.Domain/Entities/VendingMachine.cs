namespace Vending.Domain.Entities;

public class VendingMachine
{
    public Guid MachineId { get; set; }
    public Guid CompanyId { get; set; }
    public string MachineName { get; set; } = string.Empty;
    public string LocationDescription { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public short MachineTypeId { get; set; }
    public short StatusId { get; set; }
    public DateOnly InstallationDate { get; set; }
    public DateTime CreatedAt { get; set; }

    public Company? Company { get; set; }
    public MachineType? MachineType { get; set; }
    public MachineStatus? Status { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
}