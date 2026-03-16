namespace CarInventory.Domain.Entities;

public class Car
{
    public Guid Id { get; set; }

    public string Model { get; set; } = null!;

    public int Year { get; set; }

    public decimal Price { get; set; }

    public string Color { get; set; } = null!;

    public int Doors { get; set; }

    public string FuelType { get; set; } = null!;

    public Guid BrandId { get; set; }

    public Brand Brand { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}