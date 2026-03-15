using Microsoft.EntityFrameworkCore;

namespace Vending.Infrastructure.Persistence;

public static class VendingDbContextFactory
{
    public static VendingDbContext Create()
    {
        var options = new DbContextOptionsBuilder<VendingDbContext>()
            .UseNpgsql("Host=ngknn.ru;Port=5442;Database=Kuznetcov;Username=21P;Password=123")
            .Options;

        return new VendingDbContext(options);
    }
}