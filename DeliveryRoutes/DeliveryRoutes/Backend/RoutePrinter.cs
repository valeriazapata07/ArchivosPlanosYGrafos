
using System.Globalization;
using System.Text;

namespace Backend;

public static class RoutePrinter
{
    public static string Print(RoutePlanner planner, List<Stop> route, City city, int packageCount, string start)
    {
        var output = new StringBuilder();
        output.AppendLine($"Posición inicial: {start}");
        output.AppendLine($"Paquetes: {packageCount}   Ubicaciones: {city.Graph.VertexCount}   Calles: {city.StreetCount} ({city.OneWayCount} de un solo sentido)");
        output.AppendLine();

        string current = start;
        int totalMeters = 0;
        int number = 1;

        foreach (List<Stop> group in GroupByLocation(route))
        {
            string location = group[0].Location;
            string actions = DescribeActions(group);

            if (location == current)
            {
               
                output.AppendLine($"{number,2}. En {location}: {actions}.");
            }
            else
            {
                int meters = planner.DistanceBetween(current, location);
                string path = string.Join(" -> ", planner.PathBetween(current, location));
                totalMeters += meters;

                output.AppendLine($"{number,2}. Ir de {current} a {location} ({meters} m): {actions}.");
                output.AppendLine($"      Camino: {path}");
            }

            current = location;
            number++;
        }

        string kilometers = (totalMeters / 1000.0).ToString("F2", CultureInfo.InvariantCulture);
        output.AppendLine();
        output.AppendLine("Todos los paquetes fueron recogidos y entregados.");
        output.AppendLine($"Recorrido total: {kilometers} km");
        return output.ToString();
    }

    private static List<List<Stop>> GroupByLocation(List<Stop> route)
    {
        var groups = new List<List<Stop>>();

        foreach (Stop stop in route)
        {
            if (groups.Count > 0 && groups[groups.Count - 1][0].Location == stop.Location)
            {
                groups[groups.Count - 1].Add(stop);
            }
            else
            {
                groups.Add(new List<Stop> { stop });
            }
        }

        return groups;
    }

    private static string DescribeActions(List<Stop> group)
    {
        List<int> deliveries = group
            .Where(stop => stop.Kind == StopKind.Delivery)
            .Select(stop => stop.PackageId)
            .OrderBy(id => id)
            .ToList();
        List<int> pickups = group
            .Where(stop => stop.Kind == StopKind.Pickup)
            .Select(stop => stop.PackageId)
            .OrderBy(id => id)
            .ToList();

        var parts = new List<string>();
        if (deliveries.Count > 0)
        {
            parts.Add("entregar " + FormatPackages(deliveries));
        }
        if (pickups.Count > 0)
        {
            parts.Add("recoger " + FormatPackages(pickups));
        }

        return string.Join(" y ", parts);
    }

    private static string FormatPackages(List<int> ids)
    {
        if (ids.Count == 1)
        {
            return "paquete " + ids[0];
        }

        string head = string.Join(", ", ids.Take(ids.Count - 1));
        return "paquetes " + head + " y " + ids[ids.Count - 1];
    }
}