using CarInventory.Application.DTOs.Car;
using CarInventory.Application.Interfaces;
using CarInventory.Domain.Entities;

namespace CarInventory.Application.Services;

public class CarService
{
    private readonly ICarRepository _carRepository;
    private readonly IBrandRepository _brandRepository;

    public CarService(ICarRepository carRepository, IBrandRepository brandRepository)
    {
        _carRepository = carRepository;
        _brandRepository = brandRepository;
    }

    public async Task<IEnumerable<CarDto>> GetAllCarsAsync()
    {
        var cars = await _carRepository.GetAllAsync();

        return cars.Select(c => new CarDto
        {
            Id = c.Id,
            Model = c.Model,
            Year = c.Year,
            Price = c.Price,
            Color = c.Color,
            Doors = c.Doors,
            FuelType = c.FuelType,
            BrandName = c.Brand.Name
        });
    }

    public async Task<CarDto?> GetCarByIdAsync(Guid id)
    {
        var car = await _carRepository.GetByIdAsync(id);

        if (car == null) return null;

        return new CarDto
        {
            Id = car.Id,
            Model = car.Model,
            Year = car.Year,
            Price = car.Price,
            Color = car.Color,
            Doors = car.Doors,
            FuelType = car.FuelType,
            BrandName = car.Brand.Name
        };
    }

    public async Task<CarDto> CreateCarAsync(CreateCarDto dto)
    {
        var brandExists = await _brandRepository.ExistsAsync(dto.BrandId);

        if (!brandExists)
            throw new Exception("La marca no existe");

        var car = new Car
        {
            Id = Guid.NewGuid(),
            Model = dto.Model,
            Year = dto.Year,
            Price = dto.Price,
            Color = dto.Color,
            Doors = dto.Doors,
            FuelType = dto.FuelType,
            BrandId = dto.BrandId
        };

        await _carRepository.AddAsync(car);

        var createdCar = await _carRepository.GetByIdAsync(car.Id);

        return new CarDto
        {
            Id = createdCar!.Id,
            Model = createdCar.Model,
            Year = createdCar.Year,
            Price = createdCar.Price,
            Color = createdCar.Color,
            Doors = createdCar.Doors,
            FuelType = createdCar.FuelType,
            BrandName = createdCar.Brand.Name
        };
    }

    public async Task<bool> UpdateCarAsync(Guid id, UpdateCarDto dto)
    {
        var car = await _carRepository.GetByIdAsync(id);

        if (car == null) return false;

        var brandExists = await _brandRepository.ExistsAsync(dto.BrandId);

        if (!brandExists)
            throw new Exception("La marca no existe");

        car.Model = dto.Model;
        car.Year = dto.Year;
        car.Price = dto.Price;
        car.Color = dto.Color;
        car.Doors = dto.Doors;
        car.FuelType = dto.FuelType;
        car.BrandId = dto.BrandId;

        await _carRepository.UpdateAsync(car);

        return true;
    }

    public async Task<bool> DeleteCarAsync(Guid id)
    {
        var car = await _carRepository.GetByIdAsync(id);

        if (car == null) return false;

        await _carRepository.DeleteAsync(car);

        return true;
    }
}