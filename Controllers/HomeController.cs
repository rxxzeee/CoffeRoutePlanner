using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using CoffeeRoutePlanner.Models;
using CoffeeRoutePlanner.Services;

namespace CoffeeRoutePlanner.Controllers;

public class HomeController : Controller
{
    private readonly IRoutePlannerService _routePlannerService;

    public HomeController(IRoutePlannerService routePlannerService)
    {
        _routePlannerService = routePlannerService;
    }

    public IActionResult Index()
    {
        return View(CreateViewModel());
    }

    [HttpPost("api/routes/shortest")]
    public IActionResult BuildRoute([FromBody] RouteRequest request)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(request.StartNodeId))
        {
            return BadRequest(new { message = "Некоректні параметри маршруту." });
        }

        var result = _routePlannerService.BuildShortestRouteToPoint(
            request.StartNodeId,
            request.DeliveryLatitude,
            request.DeliveryLongitude);
        if (result is null)
        {
            return NotFound(new { message = "Маршрут не знайдено." });
        }

        return Ok(new
        {
            totalDistanceKm = Math.Round(result.TotalDistanceKm, 2),
            totalTimeMinutes = Math.Round(result.TotalTimeMinutes, 1),
            nearestNodeName = result.NearestNetworkNode.Name,
            nodeSequence = result.Nodes.Select(node => node.Name),
            segments = result.Segments.Select(segment => new
            {
                from = result.Nodes.First(node => node.Id == segment.FromNodeId).Name,
                to = result.Nodes.First(node => node.Id == segment.ToNodeId).Name,
                street = segment.StreetName,
                distanceKm = segment.DistanceKm,
                travelMinutes = segment.TravelTimeMinutes
            }),
            polyline = result.Polyline.Select(point => new[] { point.Latitude, point.Longitude })
        });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private RoutePlannerViewModel CreateViewModel()
    {
        var coffeeShops = _routePlannerService.GetCoffeeShops();
        var items = coffeeShops
            .Select(node => new SelectListItem
            {
                Value = node.Id,
                Text = $"{node.Name} ({node.District})"
            })
            .ToList();

        return new RoutePlannerViewModel
        {
            CoffeeShops = items,
            MapNodes = _routePlannerService
                .GetNodes()
                .Select(node => new MapNodeViewModel
                {
                    Id = node.Id,
                    Name = node.Name,
                    IsCoffeeShop = node.IsCoffeeShop,
                    Latitude = node.Latitude,
                    Longitude = node.Longitude
                })
                .ToList()
        };
    }
}
