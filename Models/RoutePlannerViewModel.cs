using Microsoft.AspNetCore.Mvc.Rendering;

namespace CoffeeRoutePlanner.Models;

public sealed class RoutePlannerViewModel
{
    public IReadOnlyList<SelectListItem> CoffeeShops { get; init; } = [];

    public IReadOnlyList<MapNodeViewModel> MapNodes { get; init; } = [];
}
