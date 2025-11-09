using Microsoft.EntityFrameworkCore;
using CompanyApi.Models.Entities;

namespace CompanyApi.Data.Repositories;

public class DepartmentRepository : Repository<Department>, IDepartmentRepository
{
    public DepartmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Department>> GetDepartmentsByCompanyIdAsync(int companyId)
    {
        return await _dbSet
            .Include(d => d.Company)
            .Where(d => d.CompanyId == companyId)
            .ToListAsync();
    }

    public async Task<Department?> GetDepartmentWithEmployeesAsync(int id)
    {
        return await _dbSet
            .Include(d => d.Employees)
            .Include(d => d.Company)
            .FirstOrDefaultAsync(d => d.Id == id);
    }
}
