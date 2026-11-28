
namespace Backend;

public class RoutePlanner
{
    private const int Restarts = 300;
    private const uint Seed = 7;

    private readonly IReadOnlyList<Package> _packages;
    private readonly Dictionary<int, Package> _packageById;
    private readonly string _start;
    private readonly string[] _points;
    private readonly Dictionary<string, ShortestPaths> _paths = new();

    private readonly int[,] _distance;
    private readonly int _startIndex;
    private readonly int[] _stopLocation;

    public RoutePlanner(Graph<string> city, IReadOnlyList<Package> packages, string start)
    {
        _packages = packages;
        _packageById = packages.ToDictionary(package => package.Id);
        _start = start;

        var points = new List<string> { start };
        foreach (Package package in packages)
        {
            points.Add(package.Pickup);
            points.Add(package.Delivery);
        }
        _points = points.Distinct().ToArray();

        var indexOf = new Dictionary<string, int>();
        for (int i = 0; i < _points.Length; i++)
        {
            indexOf[_points[i]] = i;
        }

        foreach (string point in _points)
        {
            _paths[point] = ShortestPaths.Compute(city, point);
        }

        _distance = new int[_points.Length, _points.Length];
        for (int i = 0; i < _points.Length; i++)
        {
            for (int j = 0; j < _points.Length; j++)
            {
                _distance[i, j] = _paths[_points[i]].DistanceTo(_points[j]);
            }
        }

        _startIndex = indexOf[start];
        _stopLocation = new int[packages.Count * 2];
        for (int k = 0; k < packages.Count; k++)
        {
            _stopLocation[2 * k] = indexOf[packages[k].Pickup];
            _stopLocation[2 * k + 1] = indexOf[packages[k].Delivery];
        }
    }

    public List<Stop> Plan()
    {
        int count = _packages.Count;
        var random = new SeededRandom(Seed);
        List<int>? bestRoute = null;
        long bestCost = long.MaxValue;

        for (int attempt = 0; attempt < Restarts; attempt++)
        {
           
            int[] order = Enumerable.Range(0, count).ToArray();
            for (int i = count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }

            var route = new List<int>();
            foreach (int packageIndex in order)
            {
                route = InsertBest(route, packageIndex);
            }
            long currentCost = RouteCost(route);

            bool improved = true;
            while (improved)
            {
                improved = false;
                foreach (int packageIndex in order)
                {
                    List<int> candidate = InsertBest(WithoutPackage(route, packageIndex), packageIndex);
                    long candidateCost = RouteCost(candidate);
                    if (candidateCost < currentCost)
                    {
                        route = candidate;
                        currentCost = candidateCost;
                        improved = true;
                    }
                }
            }

            if (currentCost < bestCost)
            {
                bestCost = currentCost;
                bestRoute = route;
            }
        }

        return bestRoute!.Select(ToStop).ToList();
    }

    public int TotalDistance(List<Stop> route)
    {
        int total = 0;
        string current = _start;

        foreach (Stop stop in route)
        {
            total += _paths[current].DistanceTo(stop.Location);
            current = stop.Location;
        }

        return total;
    }

    public bool IsValid(List<Stop> route)
    {
        if (route.Count != _packages.Count * 2)
        {
            return false;
        }

        var pickedUp = new HashSet<int>();
        var delivered = new HashSet<int>();

        foreach (Stop stop in route)
        {
            if (!_packageById.TryGetValue(stop.PackageId, out Package package))
            {
                return false;
            }

            if (stop.Kind == StopKind.Pickup)
            {
                if (stop.Location != package.Pickup || !pickedUp.Add(stop.PackageId))
                {
                    return false;
                }
            }
            else
            {
                bool deliveredAfterPickup = pickedUp.Contains(stop.PackageId);
                if (stop.Location != package.Delivery || !deliveredAfterPickup || !delivered.Add(stop.PackageId))
                {
                    return false;
                }
            }
        }

        return pickedUp.Count == _packages.Count && delivered.Count == _packages.Count;
    }

    public List<string> PathBetween(string origin, string destination) => _paths[origin].PathTo(destination);

    public int DistanceBetween(string origin, string destination) => _paths[origin].DistanceTo(destination);

    private Stop ToStop(int code)
    {
        int packageIndex = code / 2;
        bool isDelivery = code % 2 == 1;
        string location = _points[_stopLocation[code]];
        StopKind kind = isDelivery ? StopKind.Delivery : StopKind.Pickup;
        return new Stop(location, kind, _packages[packageIndex].Id);
    }

    private long RouteCost(List<int> route)
    {
        long total = 0;
        int current = _startIndex;

        foreach (int code in route)
        {
            int next = _stopLocation[code];
            total += _distance[current, next];
            current = next;
        }

        return total;
    }

    private static List<int> WithoutPackage(List<int> route, int packageIndex)
    {
        return route.Where(code => code / 2 != packageIndex).ToList();
    }

    private List<int> InsertBest(List<int> route, int packageIndex)
    {
        int m = route.Count;
        int pickup = _stopLocation[2 * packageIndex];
        int delivery = _stopLocation[2 * packageIndex + 1];

        long bestDelta = long.MaxValue;
        int bestPickupPosition = 0;
        int bestDeliveryPosition = 0;

        for (int i = 0; i <= m; i++)
        { 
            int before = i == 0 ? _startIndex : _stopLocation[route[i - 1]];
            bool hasAfter = i < m;
            int after = hasAfter ? _stopLocation[route[i]] : -1;

            long pickupDelta = _distance[before, pickup];
            long adjacentDelta = _distance[before, pickup] + _distance[pickup, delivery];
            if (hasAfter)
            {
                pickupDelta += _distance[pickup, after] - _distance[before, after];
                adjacentDelta += _distance[delivery, after] - _distance[before, after];
            }

            if (adjacentDelta < bestDelta)
            {
                bestDelta = adjacentDelta;
                bestPickupPosition = i;
                bestDeliveryPosition = i;
            }

            for (int j = i + 1; j <= m; j++)
            {
                int beforeDelivery = _stopLocation[route[j - 1]];
                bool hasAfterDelivery = j < m;

                long deliveryDelta = _distance[beforeDelivery, delivery];
                if (hasAfterDelivery)
                {
                    int afterDelivery = _stopLocation[route[j]];
                    deliveryDelta += _distance[delivery, afterDelivery] - _distance[beforeDelivery, afterDelivery];
                }

                long total = pickupDelta + deliveryDelta;
                if (total < bestDelta)
                {
                    bestDelta = total;
                    bestPickupPosition = i;
                    bestDeliveryPosition = j;
                }
            }
        }

        var result = new List<int>(m + 2);
        result.AddRange(route.GetRange(0, bestPickupPosition));
        result.Add(2 * packageIndex);
        result.AddRange(route.GetRange(bestPickupPosition, bestDeliveryPosition - bestPickupPosition));
        result.Add(2 * packageIndex + 1);
        result.AddRange(route.GetRange(bestDeliveryPosition, m - bestDeliveryPosition));
        return result;
    }
}