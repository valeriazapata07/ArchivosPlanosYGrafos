
using Backend;

Console.OutputEncoding = System.Text.Encoding.UTF8;

string cityPath;
string packagesPath;
string start;

if (args.Length == 0)
{

    Console.Write("Ruta del archivo del mapa (ej. city.txt): ");
    cityPath = Console.ReadLine()?.Trim() ?? "";
    Console.Write("Ruta del archivo de paquetes (ej. packages.txt): ");
    packagesPath = Console.ReadLine()?.Trim() ?? "";
    Console.Write("Posición inicial (ej. D): ");
    start = Console.ReadLine()?.Trim() ?? "";
    Console.WriteLine();
}
else if (args.Length == 3)
{
    cityPath = args[0];
    packagesPath = args[1];
    start = args[2];
}
else
{
    Console.Error.WriteLine("Uso: dotnet run -- <city.txt> <packages.txt> <posición_inicial>");
    return 1;
}

try
{
    City city = CityFile.Load(cityPath);
    List<Package> packages = PackageFile.Load(packagesPath, city.Graph);
    InputValidator.Validate(city.Graph, packages, start);

    var planner = new RoutePlanner(city.Graph, packages, start);
    List<Stop> route = planner.Plan();

    if (!planner.IsValid(route))
    {
        Console.Error.WriteLine("Error interno: la ruta calculada no es válida.");
        return 1;
    }

    Console.Write(RoutePrinter.Print(planner, route, city, packages.Count, start));
    return 0;
}
catch (DataFileException ex)
{
    Console.Error.WriteLine($"Se encontraron errores en {ex.FileName}:");
    foreach (string error in ex.Errors)
    {
        Console.Error.WriteLine($"  - {error}");
    }
    return 1;
}
catch (FileNotFoundException ex)
{
    Console.Error.WriteLine($"No se encontró el archivo: {ex.FileName}");
    return 1;
}
catch (IOException ex)
{
    Console.Error.WriteLine($"No se pudo leer un archivo: {ex.Message}");
    return 1;
}
catch (ArgumentException)
{
  
    Console.Error.WriteLine("La ruta de un archivo está vacía o no es válida.");
    return 1;
}