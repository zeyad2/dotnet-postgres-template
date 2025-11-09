using CompanyApi.Models.DTOs;

namespace CompanyApi.Services;

public interface IDepartmentService
{
    Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync();
    Task<DepartmentDto?> GetDepartmentByIdAsync(int id);
    Task<IEnumerable<DepartmentDto>> GetDepartmentsByCompanyIdAsync(int companyId);
    Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto createDto);
    Task<DepartmentDto?> UpdateDepartmentAsync(int id, UpdateDepartmentDto updateDto);
    Task<bool> DeleteDepartmentAsync(int id);
}
