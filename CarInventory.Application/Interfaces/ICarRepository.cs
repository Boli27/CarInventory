using CarInventory.Domain.Entities;

namespace CarInventory.Application.Interfaces;

public interface ICarRepository
{
    Task<IEnumerable<Car>> GetAllAsync();

    Task<Car?> GetByIdAsync(Guid id);

    Task AddAsync(Car car);

    Task UpdateAsync(Car car);

    Task DeleteAsync(Car car);
}