using AutoMapper;
using CompanyApi.Data.Repositories;
using CompanyApi.Models.DTOs;
using CompanyApi.Models.Entities;

namespace CompanyApi.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IMapper _mapper;

    public EmployeeService(IEmployeeRepository employeeRepository, IMapper mapper)
    {
        _employeeRepository = employeeRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<EmployeeDto>>(employees);
    }

    public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetEmployeeWithDetailsAsync(id);
        return employee == null ? null : _mapper.Map<EmployeeDto>(employee);
    }

    public async Task<IEnumerable<EmployeeDto>> GetEmployeesByDepartmentIdAsync(int departmentId)
    {
        var employees = await _employeeRepository.GetEmployeesByDepartmentIdAsync(departmentId);
        return _mapper.Map<IEnumerable<EmployeeDto>>(employees);
    }

    public async Task<IEnumerable<EmployeeDto>> GetEmployeesByCompanyIdAsync(int companyId)
    {
        var employees = await _employeeRepository.GetEmployeesByCompanyIdAsync(companyId);
        return _mapper.Map<IEnumerable<EmployeeDto>>(employees);
    }

    public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createDto)
    {
        var employee = _mapper.Map<Employee>(createDto);
        var createdEmployee = await _employeeRepository.AddAsync(employee);
        var employeeWithDetails = await _employeeRepository.GetEmployeeWithDetailsAsync(createdEmployee.Id);
        return _mapper.Map<EmployeeDto>(employeeWithDetails);
    }

    public async Task<EmployeeDto?> UpdateEmployeeAsync(int id, UpdateEmployeeDto updateDto)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null) return null;

        _mapper.Map(updateDto, employee);
        await _employeeRepository.UpdateAsync(employee);

        var updatedEmployee = await _employeeRepository.GetEmployeeWithDetailsAsync(id);
        return _mapper.Map<EmployeeDto>(updatedEmployee);
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null) return false;

        await _employeeRepository.DeleteAsync(employee);
        return true;
    }
}
