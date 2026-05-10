namespace CoffeeRoutePlanner.Models;

public sealed class RouteResult
{
    public required IReadOnlyList<DeliveryNode> Nodes { get; init; }

    public required IReadOnlyList<RoadSegment> Segments { get; init; }

    public required GeoPoint DeliveryPoint { get; init; }

    public required DeliveryNode NearestNetworkNode { get; init; }

    public required IReadOnlyList<GeoPoint> Polyline { get; init; }

    public double TotalDistanceKm { get; init; }

    public double TotalTimeMinutes { get; init; }
}
