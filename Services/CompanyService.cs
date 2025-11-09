using AutoMapper;
using CompanyApi.Data.Repositories;
using CompanyApi.Models.DTOs;
using CompanyApi.Models.Entities;

namespace CompanyApi.Services;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IMapper _mapper;

    public CompanyService(ICompanyRepository companyRepository, IMapper mapper)
    {
        _companyRepository = companyRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync()
    {
        var companies = await _companyRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<CompanyDto>>(companies);
    }

    public async Task<CompanyDto?> GetCompanyByIdAsync(int id)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        return company == null ? null : _mapper.Map<CompanyDto>(company);
    }

    public async Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto createDto)
    {
        var company = _mapper.Map<Company>(createDto);
        var createdCompany = await _companyRepository.AddAsync(company);
        return _mapper.Map<CompanyDto>(createdCompany);
    }

    public async Task<CompanyDto?> UpdateCompanyAsync(int id, UpdateCompanyDto updateDto)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        if (company == null) return null;

        _mapper.Map(updateDto, company);
        await _companyRepository.UpdateAsync(company);
        return _mapper.Map<CompanyDto>(company);
    }

    public async Task<bool> DeleteCompanyAsync(int id)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        if (company == null) return false;

        await _companyRepository.DeleteAsync(company);
        return true;
    }
}
