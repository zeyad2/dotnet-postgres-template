using CompanyApi.Models.DTOs;

namespace CompanyApi.Services;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync();
    Task<EmployeeDto?> GetEmployeeByIdAsync(int id);
    Task<IEnumerable<EmployeeDto>> GetEmployeesByDepartmentIdAsync(int departmentId);
    Task<IEnumerable<EmployeeDto>> GetEmployeesByCompanyIdAsync(int companyId);
    Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createDto);
    Task<EmployeeDto?> UpdateEmployeeAsync(int id, UpdateEmployeeDto updateDto);
    Task<bool> DeleteEmployeeAsync(int id);
}
