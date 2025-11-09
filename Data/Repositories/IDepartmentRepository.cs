using CompanyApi.Models.Entities;

namespace CompanyApi.Data.Repositories;

public interface IDepartmentRepository : IRepository<Department>
{
    Task<IEnumerable<Department>> GetDepartmentsByCompanyIdAsync(int companyId);
    Task<Department?> GetDepartmentWithEmployeesAsync(int id);
}
