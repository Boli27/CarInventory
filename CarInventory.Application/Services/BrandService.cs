using CarInventory.Application.DTOs.Brand;
using CarInventory.Application.Interfaces;
using CarInventory.Domain.Entities;

namespace CarInventory.Application.Services;

public class BrandService
{
    private readonly IBrandRepository _brandRepository;

    public BrandService(IBrandRepository brandRepository)
    {
        _brandRepository = brandRepository;
    }

    public async Task<IEnumerable<BrandDto>> GetAllAsync()
    {
        var brands = await _brandRepository.GetAllAsync();

        return brands.Select(b => new BrandDto
        {
            Id = b.Id,
            Name = b.Name,
            CreatedAt = b.CreatedAt
        });
    }

    public async Task<BrandDto?> GetByIdAsync(Guid id)
    {
        var brand = await _brandRepository.GetByIdAsync(id);

        if (brand == null) return null;

        return new BrandDto
        {
            Id = brand.Id,
            Name = brand.Name,
            CreatedAt = brand.CreatedAt
        };
    }

    public async Task<BrandDto> CreateAsync(CreateBrandDto dto)
    {
        var brand = new Brand
        {
            Id = Guid.NewGuid(),
            Name = dto.Name
        };

        await _brandRepository.AddAsync(brand);

        return new BrandDto
        {
            Id = brand.Id,
            Name = brand.Name,
            CreatedAt = brand.CreatedAt
        };
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateBrandDto dto)
    {
        var brand = await _brandRepository.GetByIdAsync(id);

        if (brand == null) return false;

        brand.Name = dto.Name;

        await _brandRepository.UpdateAsync(brand);

        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var brand = await _brandRepository.GetByIdAsync(id);

        if (brand == null) return false;

        await _brandRepository.DeleteAsync(brand);

        return true;
    }
}