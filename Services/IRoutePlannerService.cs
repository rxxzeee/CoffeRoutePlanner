using CoffeeRoutePlanner.Models;

namespace CoffeeRoutePlanner.Services;

public interface IRoutePlannerService
{
    IReadOnlyList<DeliveryNode> GetNodes();

    IReadOnlyList<DeliveryNode> GetCoffeeShops();

    RouteResult? BuildShortestRouteToPoint(string startNodeId, double deliveryLatitude, double deliveryLongitude);
}
