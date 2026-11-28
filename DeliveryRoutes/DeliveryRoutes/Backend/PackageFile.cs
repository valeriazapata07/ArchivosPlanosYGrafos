
using System.Globalization;

namespace Backend;

public static class PackageFile
{
    public static List<Package> Load(string path, Graph<string> city)
    {
        var errors = new List<string>();
        var pickups = new Dictionary<int, (string Location, int Line)>();
        var deliveries = new Dictionary<int, (string Location, int Line)>();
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
            if (fields.Length != 3)
            {
                errors.Add($"Línea {lineNumber}: se esperaban 3 campos (location,action,package) y hay {fields.Length}.");
                continue;
            }

            string location = fields[0];
            string action = fields[1];
            bool lineIsValid = true;

            if (!city.HasVertex(location))
            {
                errors.Add($"Línea {lineNumber}: la ubicación '{location}' no existe en el mapa.");
                lineIsValid = false;
            }

            bool isPickup = action.Equals("Pickup", StringComparison.OrdinalIgnoreCase);
            bool isDelivery = action.Equals("Delivery", StringComparison.OrdinalIgnoreCase);
            if (!isPickup && !isDelivery)
            {
                errors.Add($"Línea {lineNumber}: la acción '{action}' debe ser Pickup o Delivery.");
                lineIsValid = false;
            }

            bool idIsValid = int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out int packageId) && packageId > 0;
            if (!idIsValid)
            {
                errors.Add($"Línea {lineNumber}: el número de paquete '{fields[2]}' no es un entero mayor que 0.");
                lineIsValid = false;
            }

            if (!lineIsValid)
            {
                continue;
            }

            var target = isPickup ? pickups : deliveries;
            string kindName = isPickup ? "recogida" : "entrega";

            if (target.TryGetValue(packageId, out var existing))
            {
                errors.Add($"Línea {lineNumber}: el paquete {packageId} ya tiene una {kindName} en la línea {existing.Line}.");
            }
            else
            {
                target[packageId] = (location, lineNumber);
            }
        }

        foreach (int id in pickups.Keys.Union(deliveries.Keys).OrderBy(number => number))
        {
            if (!pickups.ContainsKey(id))
            {
                errors.Add($"Paquete {id}: falta la recogida (Pickup).");
            }
            else if (!deliveries.ContainsKey(id))
            {
                errors.Add($"Paquete {id}: falta la entrega (Delivery).");
            }
        }

        if (errors.Count == 0 && pickups.Count == 0)
        {
            errors.Add("El archivo no tiene ninguna tarea.");
        }

        if (errors.Count > 0)
        {
            throw new DataFileException(path, errors);
        }

        return pickups.Keys
            .OrderBy(id => id)
            .Select(id => new Package(id, pickups[id].Location, deliveries[id].Location))
            .ToList();
    }
}