
namespace Backend;

public static class InputValidator
{
    private const int MaxErrorsShown = 10;

    public static void Validate(Graph<string> city, IReadOnlyList<Package> packages, string start)
    {
        if (!city.HasVertex(start))
        {
            throw new DataFileException(
                "posición inicial",
                new List<string> { $"La posición inicial '{start}' no existe en el mapa." });
        }

        var points = new List<string> { start };
        foreach (Package package in packages)
        {
            points.Add(package.Pickup);
            points.Add(package.Delivery);
        }
        points = points.Distinct().ToList();

        var errors = new List<string>();
        foreach (string source in points)
        {
            ShortestPaths paths = ShortestPaths.Compute(city, source);
            foreach (string target in points)
            {
                if (!paths.IsReachable(target))
                {
                    errors.Add($"Desde '{source}' no se puede llegar a '{target}' respetando el sentido de las calles.");
                }
            }
        }

        if (errors.Count > 0)
        {
            List<string> shown = errors.Take(MaxErrorsShown).ToList();
            if (errors.Count > MaxErrorsShown)
            {
                shown.Add($"... y {errors.Count - MaxErrorsShown} problema(s) más de alcanzabilidad.");
            }

            throw new DataFileException("alcanzabilidad de los puntos", shown);
        }
    }
}