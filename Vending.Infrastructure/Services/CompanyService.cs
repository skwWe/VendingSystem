using Microsoft.EntityFrameworkCore;
using Npgsql;
using Vending.Application.Companies;
using Vending.Domain.Entities;
using Vending.Infrastructure.Persistence;

namespace Vending.Infrastructure.Services;

public class CompanyService : ICompanyService
{
    public async Task<List<CompanyDto>> GetAllAsync()
    {
        await using var db = VendingDbContextFactory.Create();

        return await db.Companies
            .AsNoTracking()
            .OrderBy(x => x.CompanyName)
            .Select(x => new CompanyDto
            {
                CompanyId = x.CompanyId,
                CompanyName = x.CompanyName,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<CompanyDto> CreateAsync(string companyName)
    {
        await using var db = VendingDbContextFactory.Create();

        var normalizedName = companyName.Trim();

        var entity = new Company
        {
            CompanyId = Guid.NewGuid(),
            CompanyName = normalizedName,
            CreatedAt = DateTime.UtcNow
        };

        db.Companies.Add(entity);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            throw new InvalidOperationException("Компания с таким названием уже существует.");
        }

        return new CompanyDto
        {
            CompanyId = entity.CompanyId,
            CompanyName = entity.CompanyName,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<bool> UpdateAsync(Guid companyId, string companyName)
    {
        await using var db = VendingDbContextFactory.Create();

        var entity = await db.Companies.FirstOrDefaultAsync(x => x.CompanyId == companyId);
        if (entity is null)
            return false;

        entity.CompanyName = companyName.Trim();

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            throw new InvalidOperationException("Компания с таким названием уже существует.");
        }

        return true;
    }

    public async Task<bool> DeleteAsync(Guid companyId)
    {
        await using var db = VendingDbContextFactory.Create();

        var entity = await db.Companies.FirstOrDefaultAsync(x => x.CompanyId == companyId);
        if (entity is null)
            return false;

        db.Companies.Remove(entity);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException("Нельзя удалить компанию, потому что она связана с другими данными.");
        }

        return true;
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is PostgresException pgEx && pgEx.SqlState == PostgresErrorCodes.UniqueViolation;
    }
}