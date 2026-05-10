namespace CoffeeRoutePlanner.Models;

public sealed class DeliveryNode
{
    public required string Id { get; init; }

    public required string Name { get; init; }

    public required string District { get; init; }

    public bool IsCoffeeShop { get; init; }

    public double Latitude { get; init; }

    public double Longitude { get; init; }
}
