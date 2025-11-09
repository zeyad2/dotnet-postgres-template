using CompanyApi.Models.Entities;

namespace CompanyApi.Data.Repositories;

public interface ICompanyRepository : IRepository<Company>
{
    Task<Company?> GetCompanyWithDepartmentsAsync(int id);
    Task<Company?> GetCompanyWithEmployeesAsync(int id);
}
