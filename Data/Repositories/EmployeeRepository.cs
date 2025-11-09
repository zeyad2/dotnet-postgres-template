using Microsoft.EntityFrameworkCore;
using CompanyApi.Models.Entities;

namespace CompanyApi.Data.Repositories;

public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Employee>> GetEmployeesByDepartmentIdAsync(int departmentId)
    {
        return await _dbSet
            .Include(e => e.Department)
            .Include(e => e.Company)
            .Where(e => e.DepartmentId == departmentId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Employee>> GetEmployeesByCompanyIdAsync(int companyId)
    {
        return await _dbSet
            .Include(e => e.Department)
            .Include(e => e.Company)
            .Where(e => e.CompanyId == companyId)
            .ToListAsync();
    }

    public async Task<Employee?> GetEmployeeWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(e => e.Department)
            .Include(e => e.Company)
            .FirstOrDefaultAsync(e => e.Id == id);
    }
}
