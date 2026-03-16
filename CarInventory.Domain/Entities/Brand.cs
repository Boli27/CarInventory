namespace CarInventory.Domain.Entities;

public class Brand
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Car> Cars { get; set; } = new List<Car>();
}