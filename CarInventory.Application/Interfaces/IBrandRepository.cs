using CarInventory.Domain.Entities;

namespace CarInventory.Application.Interfaces;

public interface IBrandRepository
{
    Task<IEnumerable<Brand>> GetAllAsync();

    Task<Brand?> GetByIdAsync(Guid id);

    Task AddAsync(Brand brand);

    Task UpdateAsync(Brand brand);

    Task DeleteAsync(Brand brand);

    Task<bool> ExistsAsync(Guid id);
}