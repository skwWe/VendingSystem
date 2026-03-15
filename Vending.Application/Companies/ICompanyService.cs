namespace Vending.Application.Companies;

public interface ICompanyService
{
    Task<List<CompanyDto>> GetAllAsync();
    Task<CompanyDto> CreateAsync(string companyName);
    Task<bool> UpdateAsync(Guid companyId, string companyName);
    Task<bool> DeleteAsync(Guid companyId);
}