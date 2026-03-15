using Microsoft.EntityFrameworkCore;
using System.Data;
using Vending.Domain.Entities;

namespace Vending.Infrastructure.Persistence;

public class VendingDbContext : DbContext
{
    public VendingDbContext(DbContextOptions<VendingDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<VendingMachine> VendingMachines => Set<VendingMachine>();
    public DbSet<MachineStatus> MachineStatuses => Set<MachineStatus>();
    public DbSet<MachineType> MachineTypes => Set<MachineType>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("Vending");

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");
            entity.HasKey(x => x.RoleId);

            entity.Property(x => x.RoleId).HasColumnName("role_id");
            entity.Property(x => x.RoleName).HasColumnName("role_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.UserId);

            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.RoleId).HasColumnName("role_id");
            entity.Property(x => x.FullName).HasColumnName("full_name");
            entity.Property(x => x.Email).HasColumnName("email");
            entity.Property(x => x.Phone).HasColumnName("phone");
            entity.Property(x => x.PasswordHash).HasColumnName("password_hash");
            entity.Property(x => x.IsEmailConfirmed).HasColumnName("is_email_confirmed");
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.IsManager).HasColumnName("is_manager");
            entity.Property(x => x.IsEngineer).HasColumnName("is_engineer");
            entity.Property(x => x.IsOperator).HasColumnName("is_operator");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");

            entity.HasOne(x => x.Role)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("companies");
            entity.HasKey(x => x.CompanyId);

            entity.Property(x => x.CompanyId).HasColumnName("company_id");
            entity.Property(x => x.CompanyName).HasColumnName("company_name");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<MachineStatus>(entity =>
        {
            entity.ToTable("machine_statuses");
            entity.HasKey(x => x.StatusId);

            entity.Property(x => x.StatusId).HasColumnName("status_id");
            entity.Property(x => x.StatusName).HasColumnName("status_name");
        });

        modelBuilder.Entity<MachineType>(entity =>
        {
            entity.ToTable("machine_types");
            entity.HasKey(x => x.MachineTypeId);

            entity.Property(x => x.MachineTypeId).HasColumnName("machine_type_id");
            entity.Property(x => x.TypeName).HasColumnName("type_name");
        });

        modelBuilder.Entity<VendingMachine>(entity =>
        {
            entity.ToTable("vending_machines");
            entity.HasKey(x => x.MachineId);

            entity.Property(x => x.MachineId).HasColumnName("machine_id");
            entity.Property(x => x.CompanyId).HasColumnName("company_id");
            entity.Property(x => x.MachineName).HasColumnName("machine_name");
            entity.Property(x => x.LocationDescription).HasColumnName("location_description");
            entity.Property(x => x.ModelName).HasColumnName("model_name");
            entity.Property(x => x.MachineTypeId).HasColumnName("machine_type_id");
            entity.Property(x => x.StatusId).HasColumnName("status_id");
            entity.Property(x => x.InstallationDate).HasColumnName("installation_date");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");

            entity.HasOne(x => x.Company)
                .WithMany(x => x.VendingMachines)
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.MachineType)
                .WithMany(x => x.VendingMachines)
                .HasForeignKey(x => x.MachineTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Status)
                .WithMany(x => x.VendingMachines)
                .HasForeignKey(x => x.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(x => x.ProductId);

            entity.Property(x => x.ProductId).HasColumnName("product_id");
            entity.Property(x => x.ProductName).HasColumnName("product_name");
            entity.Property(x => x.Description).HasColumnName("description");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.ToTable("payment_methods");
            entity.HasKey(x => x.PaymentMethodId);

            entity.Property(x => x.PaymentMethodId).HasColumnName("payment_method_id");
            entity.Property(x => x.MethodName).HasColumnName("method_name");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.ToTable("sales");
            entity.HasKey(x => x.SaleId);

            entity.Property(x => x.SaleId).HasColumnName("sale_id");
            entity.Property(x => x.MachineId).HasColumnName("machine_id");
            entity.Property(x => x.ProductId).HasColumnName("product_id");
            entity.Property(x => x.PaymentMethodId).HasColumnName("payment_method_id");
            entity.Property(x => x.Quantity).HasColumnName("quantity");
            entity.Property(x => x.UnitPrice).HasColumnName("unit_price");
            entity.Property(x => x.TotalAmount).HasColumnName("total_amount");
            entity.Property(x => x.SaleDateTime).HasColumnName("sale_datetime");

            entity.HasOne(x => x.Machine)
                .WithMany(x => x.Sales)
                .HasForeignKey(x => x.MachineId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Product)
                .WithMany(x => x.Sales)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.PaymentMethod)
                .WithMany(x => x.Sales)
                .HasForeignKey(x => x.PaymentMethodId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MaintenanceRecord>(entity =>
        {
            entity.ToTable("maintenance_records");
            entity.HasKey(x => x.MaintenanceId);

            entity.Property(x => x.MaintenanceId).HasColumnName("maintenance_id");
            entity.Property(x => x.MachineId).HasColumnName("machine_id");
            entity.Property(x => x.PerformerUserId).HasColumnName("performer_user_id");
            entity.Property(x => x.ServiceDate).HasColumnName("service_date");
            entity.Property(x => x.WorkDescription).HasColumnName("work_description");
            entity.Property(x => x.Problems).HasColumnName("problems");

            entity.HasOne(x => x.Machine)
                .WithMany(x => x.MaintenanceRecords)
                .HasForeignKey(x => x.MachineId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.PerformerUser)
                .WithMany(x => x.MaintenanceRecords)
                .HasForeignKey(x => x.PerformerUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}