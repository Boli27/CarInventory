namespace CarInventory.Application.DTOs.Brand;

public class BrandDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}