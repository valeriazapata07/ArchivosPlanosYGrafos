
using System.Globalization;

namespace Backend;

public static class CityFile
{
    public static City Load(string path)
    {
        var errors = new List<string>();
        var graph = new Graph<string>();
        var seenStreets = new Dictionary<string, int>();
        int streetCount = 0;
        int oneWayCount = 0;
        int lineNumber = 0;

        foreach (string rawLine in File.ReadLines(path))
        {
            lineNumber++;
            string line = rawLine.Trim();

            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            string[] fields = line.Split(',').Select(field => field.Trim()).ToArray();
            if (fields.Length != 4)
            {
                errors.Add($"Línea {lineNumber}: se esperaban 4 campos (from,to,distance_in_meters,direction) y hay {fields.Length}.");
                continue;
            }

            string origin = fields[0];
            string destination = fields[1];
            string direction = fields[3];
            bool lineIsValid = true;

            if (origin.Length == 0 || destination.Length == 0)
            {
                errors.Add($"Línea {lineNumber}: falta el nombre de una ubicación.");
                lineIsValid = false;
            }
            else if (origin == destination)
            {
                errors.Add($"Línea {lineNumber}: una calle no puede empezar y terminar en el mismo punto ({origin}).");
                lineIsValid = false;
            }

            bool distanceIsValid = int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out int meters) && meters > 0;
            if (!distanceIsValid)
            {
                errors.Add($"Línea {lineNumber}: la distancia '{fields[2]}' no es un número entero positivo.");
                lineIsValid = false;
            }

            bool isTwoWay = direction.Equals("TwoWay", StringComparison.OrdinalIgnoreCase);
            bool isOneWay = direction.Equals("OneWay", StringComparison.OrdinalIgnoreCase);
            if (!isTwoWay && !isOneWay)
            {
                errors.Add($"Línea {lineNumber}: el sentido '{direction}' debe ser TwoWay u OneWay.");
                lineIsValid = false;
            }

            if (!lineIsValid)
            {
                continue;
            }

            string key = string.CompareOrdinal(origin, destination) < 0
                ? origin + "|" + destination
                : destination + "|" + origin;

            if (seenStreets.TryGetValue(key, out int firstLine))
            {
                errors.Add($"Línea {lineNumber}: la calle {origin}-{destination} ya apareció en la línea {firstLine} (A,B y B,A son la misma calle).");
                continue;
            }

            seenStreets[key] = lineNumber;
            streetCount++;

            graph.AddEdge(origin, destination, meters);
            if (isTwoWay)
            {
                graph.AddEdge(destination, origin, meters);
            }
            else
            {
                oneWayCount++;
            }
        }

        if (errors.Count == 0 && streetCount == 0)
        {
            errors.Add("El archivo no tiene ninguna calle.");
        }

        if (errors.Count > 0)
        {
            throw new DataFileException(path, errors);
        }

        return new City(graph, streetCount, oneWayCount);
    }
}