using AutoMapper;
using CompanyApi.Data.Repositories;
using CompanyApi.Models.DTOs;
using CompanyApi.Models.Entities;

namespace CompanyApi.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IMapper _mapper;

    public DepartmentService(IDepartmentRepository departmentRepository, IMapper mapper)
    {
        _departmentRepository = departmentRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync()
    {
        var departments = await _departmentRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<DepartmentDto>>(departments);
    }

    public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
    {
        var department = await _departmentRepository.GetByIdAsync(id);
        return department == null ? null : _mapper.Map<DepartmentDto>(department);
    }

    public async Task<IEnumerable<DepartmentDto>> GetDepartmentsByCompanyIdAsync(int companyId)
    {
        var departments = await _departmentRepository.GetDepartmentsByCompanyIdAsync(companyId);
        return _mapper.Map<IEnumerable<DepartmentDto>>(departments);
    }

    public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto createDto)
    {
        var department = _mapper.Map<Department>(createDto);
        var createdDepartment = await _departmentRepository.AddAsync(department);
        return _mapper.Map<DepartmentDto>(createdDepartment);
    }

    public async Task<DepartmentDto?> UpdateDepartmentAsync(int id, UpdateDepartmentDto updateDto)
    {
        var department = await _departmentRepository.GetByIdAsync(id);
        if (department == null) return null;

        _mapper.Map(updateDto, department);
        await _departmentRepository.UpdateAsync(department);
        return _mapper.Map<DepartmentDto>(department);
    }

    public async Task<bool> DeleteDepartmentAsync(int id)
    {
        var department = await _departmentRepository.GetByIdAsync(id);
        if (department == null) return false;

        await _departmentRepository.DeleteAsync(department);
        return true;
    }
}
