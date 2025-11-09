using CompanyApi.Models.DTOs;

namespace CompanyApi.Services;

public interface ICompanyService
{
    Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync();
    Task<CompanyDto?> GetCompanyByIdAsync(int id);
    Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto createDto);
    Task<CompanyDto?> UpdateCompanyAsync(int id, UpdateCompanyDto updateDto);
    Task<bool> DeleteCompanyAsync(int id);
}
