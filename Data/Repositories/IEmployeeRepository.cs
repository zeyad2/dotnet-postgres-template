using CompanyApi.Models.Entities;

namespace CompanyApi.Data.Repositories;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<IEnumerable<Employee>> GetEmployeesByDepartmentIdAsync(int departmentId);
    Task<IEnumerable<Employee>> GetEmployeesByCompanyIdAsync(int companyId);
    Task<Employee?> GetEmployeeWithDetailsAsync(int id);
}
