using System.ComponentModel.DataAnnotations;

namespace CoffeeRoutePlanner.Models;

public sealed class RouteRequest
{
    [Required]
    public string? StartNodeId { get; init; }

    [Range(-90, 90)]
    public double DeliveryLatitude { get; init; }

    [Range(-180, 180)]
    public double DeliveryLongitude { get; init; }
}
