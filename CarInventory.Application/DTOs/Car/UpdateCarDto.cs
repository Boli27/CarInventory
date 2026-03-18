namespace CarInventory.Application.DTOs.Car;

public class UpdateCarDto
{
    public string Model { get; set; } = null!;

    public int Year { get; set; }

    public decimal Price { get; set; }

    public string Color { get; set; } = null!;

    public int Doors { get; set; }

    public string FuelType { get; set; } = null!;

    public Guid BrandId { get; set; }
}