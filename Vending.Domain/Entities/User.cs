namespace Vending.Domain.Entities;

public class User
{
    public Guid UserId { get; set; }
    public short RoleId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? PasswordHash { get; set; }
    public bool IsEmailConfirmed { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsManager { get; set; }
    public bool IsEngineer { get; set; }
    public bool IsOperator { get; set; }

    public Role? Role { get; set; }
    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
}