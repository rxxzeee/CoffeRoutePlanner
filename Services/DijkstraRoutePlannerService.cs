using CoffeeRoutePlanner.Models;

namespace CoffeeRoutePlanner.Services;

public sealed class DijkstraRoutePlannerService : IRoutePlannerService
{
    private readonly IReadOnlyList<DeliveryNode> _nodes;
    private readonly IReadOnlyList<RoadSegment> _segments;
    private readonly Dictionary<string, List<RoadSegment>> _graph;
    private readonly Dictionary<string, DeliveryNode> _nodeById;

    public DijkstraRoutePlannerService()
    {
        _nodes =
        [
            new DeliveryNode { Id = "C0", Name = "Кав'ярня Central Beans", District = "Центр", IsCoffeeShop = true, Latitude = 50.4509, Longitude = 30.5234 },
            new DeliveryNode { Id = "C1", Name = "Кав'ярня Podil Roast", District = "Поділ", IsCoffeeShop = true, Latitude = 50.4677, Longitude = 30.5171 },
            new DeliveryNode { Id = "C2", Name = "Кав'ярня River Brew", District = "Осокорки", IsCoffeeShop = true, Latitude = 50.3956, Longitude = 30.6161 },
            new DeliveryNode { Id = "N1", Name = "БЦ Skyline", District = "Печерськ", IsCoffeeShop = false, Latitude = 50.4322, Longitude = 30.5329 },
            new DeliveryNode { Id = "N2", Name = "ЖК River Park", District = "Осокорки", IsCoffeeShop = false, Latitude = 50.4017, Longitude = 30.6058 },
            new DeliveryNode { Id = "N3", Name = "ТЦ Galaxy", District = "Дарниця", IsCoffeeShop = false, Latitude = 50.4446, Longitude = 30.6388 },
            new DeliveryNode { Id = "N4", Name = "IT Hub North", District = "Лук'янівка", IsCoffeeShop = false, Latitude = 50.4628, Longitude = 30.4814 },
            new DeliveryNode { Id = "N5", Name = "Campus Residence", District = "Голосіїв", IsCoffeeShop = false, Latitude = 50.3819, Longitude = 30.4893 },
            new DeliveryNode { Id = "N6", Name = "Business Quarter", District = "Поділ", IsCoffeeShop = false, Latitude = 50.4712, Longitude = 30.5156 },
            new DeliveryNode { Id = "N7", Name = "Darnytsia Hub", District = "Дарниця", IsCoffeeShop = false, Latitude = 50.4328, Longitude = 30.6502 },
            new DeliveryNode { Id = "N8", Name = "South Gateway", District = "Деміївка", IsCoffeeShop = false, Latitude = 50.4022, Longitude = 30.5219 }
        ];

        _segments =
        [
            new RoadSegment { FromNodeId = "C0", ToNodeId = "N1", DistanceKm = 2.2, TravelTimeMinutes = 8, StreetName = "вул. Хрещатик", ShapePoints = [new GeoPoint { Latitude = 50.4509, Longitude = 30.5234 }, new GeoPoint { Latitude = 50.4448, Longitude = 30.5282 }, new GeoPoint { Latitude = 50.4322, Longitude = 30.5329 }] },
            new RoadSegment { FromNodeId = "C0", ToNodeId = "N4", DistanceKm = 3.3, TravelTimeMinutes = 11, StreetName = "просп. Перемоги", ShapePoints = [new GeoPoint { Latitude = 50.4509, Longitude = 30.5234 }, new GeoPoint { Latitude = 50.4563, Longitude = 30.5057 }, new GeoPoint { Latitude = 50.4628, Longitude = 30.4814 }] },
            new RoadSegment { FromNodeId = "C0", ToNodeId = "N6", DistanceKm = 4.1, TravelTimeMinutes = 13, StreetName = "вул. Набережна", ShapePoints = [new GeoPoint { Latitude = 50.4509, Longitude = 30.5234 }, new GeoPoint { Latitude = 50.4617, Longitude = 30.5226 }, new GeoPoint { Latitude = 50.4712, Longitude = 30.5156 }] },
            new RoadSegment { FromNodeId = "C1", ToNodeId = "N6", DistanceKm = 1.1, TravelTimeMinutes = 4, StreetName = "вул. Сагайдачного", ShapePoints = [new GeoPoint { Latitude = 50.4677, Longitude = 30.5171 }, new GeoPoint { Latitude = 50.4692, Longitude = 30.5162 }, new GeoPoint { Latitude = 50.4712, Longitude = 30.5156 }] },
            new RoadSegment { FromNodeId = "C1", ToNodeId = "N4", DistanceKm = 2.8, TravelTimeMinutes = 9, StreetName = "вул. Верхній Вал", ShapePoints = [new GeoPoint { Latitude = 50.4677, Longitude = 30.5171 }, new GeoPoint { Latitude = 50.4679, Longitude = 30.5001 }, new GeoPoint { Latitude = 50.4628, Longitude = 30.4814 }] },
            new RoadSegment { FromNodeId = "C2", ToNodeId = "N2", DistanceKm = 1.5, TravelTimeMinutes = 5, StreetName = "вул. Дніпровська набережна", ShapePoints = [new GeoPoint { Latitude = 50.3956, Longitude = 30.6161 }, new GeoPoint { Latitude = 50.3989, Longitude = 30.6118 }, new GeoPoint { Latitude = 50.4017, Longitude = 30.6058 }] },
            new RoadSegment { FromNodeId = "C2", ToNodeId = "N7", DistanceKm = 4.5, TravelTimeMinutes = 14, StreetName = "вул. Центральна", ShapePoints = [new GeoPoint { Latitude = 50.3956, Longitude = 30.6161 }, new GeoPoint { Latitude = 50.4109, Longitude = 30.6302 }, new GeoPoint { Latitude = 50.4328, Longitude = 30.6502 }] },
            new RoadSegment { FromNodeId = "N1", ToNodeId = "N2", DistanceKm = 5.7, TravelTimeMinutes = 17, StreetName = "Південний міст", ShapePoints = [new GeoPoint { Latitude = 50.4322, Longitude = 30.5329 }, new GeoPoint { Latitude = 50.4179, Longitude = 30.5682 }, new GeoPoint { Latitude = 50.4017, Longitude = 30.6058 }] },
            new RoadSegment { FromNodeId = "N1", ToNodeId = "N3", DistanceKm = 4.0, TravelTimeMinutes = 14, StreetName = "вул. Дніпровська", ShapePoints = [new GeoPoint { Latitude = 50.4322, Longitude = 30.5329 }, new GeoPoint { Latitude = 50.4398, Longitude = 30.5812 }, new GeoPoint { Latitude = 50.4446, Longitude = 30.6388 }] },
            new RoadSegment { FromNodeId = "N2", ToNodeId = "N3", DistanceKm = 2.1, TravelTimeMinutes = 7, StreetName = "вул. Зарічна", ShapePoints = [new GeoPoint { Latitude = 50.4017, Longitude = 30.6058 }, new GeoPoint { Latitude = 50.4212, Longitude = 30.6222 }, new GeoPoint { Latitude = 50.4446, Longitude = 30.6388 }] },
            new RoadSegment { FromNodeId = "N2", ToNodeId = "N7", DistanceKm = 3.0, TravelTimeMinutes = 10, StreetName = "вул. Ревуцького", ShapePoints = [new GeoPoint { Latitude = 50.4017, Longitude = 30.6058 }, new GeoPoint { Latitude = 50.4171, Longitude = 30.6308 }, new GeoPoint { Latitude = 50.4328, Longitude = 30.6502 }] },
            new RoadSegment { FromNodeId = "N3", ToNodeId = "N5", DistanceKm = 6.2, TravelTimeMinutes = 19, StreetName = "просп. Бажана", ShapePoints = [new GeoPoint { Latitude = 50.4446, Longitude = 30.6388 }, new GeoPoint { Latitude = 50.4103, Longitude = 30.5823 }, new GeoPoint { Latitude = 50.3819, Longitude = 30.4893 }] },
            new RoadSegment { FromNodeId = "N3", ToNodeId = "N7", DistanceKm = 1.6, TravelTimeMinutes = 5, StreetName = "Харківське шосе", ShapePoints = [new GeoPoint { Latitude = 50.4446, Longitude = 30.6388 }, new GeoPoint { Latitude = 50.4393, Longitude = 30.6452 }, new GeoPoint { Latitude = 50.4328, Longitude = 30.6502 }] },
            new RoadSegment { FromNodeId = "N4", ToNodeId = "N5", DistanceKm = 4.4, TravelTimeMinutes = 13, StreetName = "вул. Саксаганського", ShapePoints = [new GeoPoint { Latitude = 50.4628, Longitude = 30.4814 }, new GeoPoint { Latitude = 50.4359, Longitude = 30.4847 }, new GeoPoint { Latitude = 50.3819, Longitude = 30.4893 }] },
            new RoadSegment { FromNodeId = "N4", ToNodeId = "N6", DistanceKm = 2.5, TravelTimeMinutes = 8, StreetName = "вул. Кирилівська", ShapePoints = [new GeoPoint { Latitude = 50.4628, Longitude = 30.4814 }, new GeoPoint { Latitude = 50.4686, Longitude = 30.4994 }, new GeoPoint { Latitude = 50.4712, Longitude = 30.5156 }] },
            new RoadSegment { FromNodeId = "N6", ToNodeId = "N5", DistanceKm = 5.0, TravelTimeMinutes = 15, StreetName = "вул. Набережно-Хрещатицька", ShapePoints = [new GeoPoint { Latitude = 50.4712, Longitude = 30.5156 }, new GeoPoint { Latitude = 50.4428, Longitude = 30.5086 }, new GeoPoint { Latitude = 50.3819, Longitude = 30.4893 }] },
            new RoadSegment { FromNodeId = "N6", ToNodeId = "N3", DistanceKm = 6.6, TravelTimeMinutes = 22, StreetName = "Подільсько-Воскресенський", ShapePoints = [new GeoPoint { Latitude = 50.4712, Longitude = 30.5156 }, new GeoPoint { Latitude = 50.4684, Longitude = 30.5851 }, new GeoPoint { Latitude = 50.4446, Longitude = 30.6388 }] },
            new RoadSegment { FromNodeId = "N5", ToNodeId = "N8", DistanceKm = 2.2, TravelTimeMinutes = 8, StreetName = "просп. Голосіївський", ShapePoints = [new GeoPoint { Latitude = 50.3819, Longitude = 30.4893 }, new GeoPoint { Latitude = 50.3926, Longitude = 30.5032 }, new GeoPoint { Latitude = 50.4022, Longitude = 30.5219 }] },
            new RoadSegment { FromNodeId = "N1", ToNodeId = "N8", DistanceKm = 3.2, TravelTimeMinutes = 11, StreetName = "бульв. Миколи Міхновського", ShapePoints = [new GeoPoint { Latitude = 50.4322, Longitude = 30.5329 }, new GeoPoint { Latitude = 50.4205, Longitude = 30.5286 }, new GeoPoint { Latitude = 50.4022, Longitude = 30.5219 }] }
        ];

        _nodeById = _nodes.ToDictionary(node => node.Id, node => node, StringComparer.Ordinal);
        _graph = BuildAdjacencyList(_segments);
    }

    public IReadOnlyList<DeliveryNode> GetNodes()
    {
        return _nodes;
    }

    public IReadOnlyList<DeliveryNode> GetCoffeeShops()
    {
        return _nodes.Where(node => node.IsCoffeeShop).OrderBy(node => node.Name).ToList();
    }

    public RouteResult? BuildShortestRouteToPoint(string startNodeId, double deliveryLatitude, double deliveryLongitude)
    {
        if (!_nodeById.TryGetValue(startNodeId, out var startNode))
        {
            return null;
        }

        if (!startNode.IsCoffeeShop)
        {
            return null;
        }

        var nearestNode = FindNearestNode(deliveryLatitude, deliveryLongitude);
        var endNodeId = nearestNode.Id;

        var distances = _nodeById.Keys.ToDictionary(nodeId => nodeId, _ => double.PositiveInfinity, StringComparer.Ordinal);
        var previousNode = new Dictionary<string, string?>(StringComparer.Ordinal);
        var previousSegment = new Dictionary<string, RoadSegment>(StringComparer.Ordinal);
        var queue = new PriorityQueue<string, double>();

        distances[startNodeId] = 0;
        queue.Enqueue(startNodeId, 0);

        while (queue.Count > 0)
        {
            queue.TryDequeue(out var currentNodeId, out var currentDistance);
            if (currentNodeId is null || currentDistance > distances[currentNodeId])
            {
                continue;
            }

            if (string.Equals(currentNodeId, endNodeId, StringComparison.Ordinal))
            {
                break;
            }

            if (!_graph.TryGetValue(currentNodeId, out var outgoingSegments))
            {
                continue;
            }

            foreach (var segment in outgoingSegments)
            {
                var nextNodeId = segment.ToNodeId;
                var candidateDistance = distances[currentNodeId] + segment.TravelTimeMinutes;

                if (candidateDistance < distances[nextNodeId])
                {
                    distances[nextNodeId] = candidateDistance;
                    previousNode[nextNodeId] = currentNodeId;
                    previousSegment[nextNodeId] = segment;
                    queue.Enqueue(nextNodeId, candidateDistance);
                }
            }
        }

        if (double.IsPositiveInfinity(distances[endNodeId]))
        {
            return null;
        }

        var routeNodes = new List<DeliveryNode>();
        var routeSegments = new List<RoadSegment>();
        var walker = endNodeId;
        while (true)
        {
            routeNodes.Add(_nodeById[walker]);
            if (string.Equals(walker, startNodeId, StringComparison.Ordinal))
            {
                break;
            }

            if (!previousNode.TryGetValue(walker, out var prevNodeId) || prevNodeId is null)
            {
                return null;
            }

            routeSegments.Add(previousSegment[walker]);
            walker = prevNodeId;
        }

        routeNodes.Reverse();
        routeSegments.Reverse();

        var polyline = BuildPolylineFromSegments(routeSegments);

        return new RouteResult
        {
            Nodes = routeNodes,
            Segments = routeSegments,
            DeliveryPoint = new GeoPoint { Latitude = nearestNode.Latitude, Longitude = nearestNode.Longitude },
            NearestNetworkNode = nearestNode,
            Polyline = polyline,
            TotalDistanceKm = routeSegments.Sum(segment => segment.DistanceKm),
            TotalTimeMinutes = routeSegments.Sum(segment => segment.TravelTimeMinutes)
        };
    }

    private DeliveryNode FindNearestNode(double latitude, double longitude)
    {
        return _nodes
            .OrderBy(node => HaversineKm(latitude, longitude, node.Latitude, node.Longitude))
            .First();
    }

    private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double earthRadiusKm = 6371.0;
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return earthRadiusKm * c;
    }

    private static double ToRadians(double degrees)
    {
        return degrees * (Math.PI / 180.0);
    }

    private static Dictionary<string, List<RoadSegment>> BuildAdjacencyList(IEnumerable<RoadSegment> segments)
    {
        var graph = new Dictionary<string, List<RoadSegment>>(StringComparer.Ordinal);

        foreach (var segment in segments)
        {
            AddDirectedEdge(graph, segment.FromNodeId, segment);
            AddDirectedEdge(graph, segment.ToNodeId, new RoadSegment
            {
                FromNodeId = segment.ToNodeId,
                ToNodeId = segment.FromNodeId,
                DistanceKm = segment.DistanceKm,
                TravelTimeMinutes = segment.TravelTimeMinutes,
                StreetName = segment.StreetName,
                ShapePoints = segment.ShapePoints.Reverse().ToList()
            });
        }

        return graph;
    }

    private static void AddDirectedEdge(Dictionary<string, List<RoadSegment>> graph, string fromNodeId, RoadSegment segment)
    {
        if (!graph.TryGetValue(fromNodeId, out var edges))
        {
            edges = [];
            graph[fromNodeId] = edges;
        }

        edges.Add(segment);
    }

    private static IReadOnlyList<GeoPoint> BuildPolylineFromSegments(IReadOnlyList<RoadSegment> segments)
    {
        var points = new List<GeoPoint>();
        for (var i = 0; i < segments.Count; i++)
        {
            var segmentPoints = segments[i].ShapePoints;
            if (segmentPoints.Count == 0)
            {
                continue;
            }

            if (i > 0)
            {
                points.AddRange(segmentPoints.Skip(1));
            }
            else
            {
                points.AddRange(segmentPoints);
            }
        }

        return points;
    }
}
