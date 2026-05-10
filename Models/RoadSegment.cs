namespace CoffeeRoutePlanner.Models;

public sealed class RoadSegment
{
    public required string FromNodeId { get; init; }

    public required string ToNodeId { get; init; }

    public required double DistanceKm { get; init; }

    public required double TravelTimeMinutes { get; init; }

    public required string StreetName { get; init; }

    public required IReadOnlyList<GeoPoint> ShapePoints { get; init; }
}
