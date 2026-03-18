namespace CarInventory.Application.DTOs.Car;

public class CarDto
{
    public Guid Id { get; set; }

    public string Model { get; set; } = null!;

    public int Year { get; set; }

    public decimal Price { get; set; }

    public string Color { get; set; } = null!;

    public int Doors { get; set; }

    public string FuelType { get; set; } = null!;

    public string BrandName { get; set; } = null!;
}