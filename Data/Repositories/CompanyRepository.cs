using Microsoft.EntityFrameworkCore;
using CompanyApi.Models.Entities;

namespace CompanyApi.Data.Repositories;

public class CompanyRepository : Repository<Company>, ICompanyRepository
{
    public CompanyRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Company?> GetCompanyWithDepartmentsAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Departments)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Company?> GetCompanyWithEmployeesAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Employees)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}
