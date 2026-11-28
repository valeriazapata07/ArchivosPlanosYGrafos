
namespace Backend;

public class ShortestPaths
{
    private readonly Dictionary<string, int> _distance;
    private readonly Dictionary<string, string> _previous;

    public string Source { get; }

    private ShortestPaths(string source, Dictionary<string, int> distance, Dictionary<string, string> previous)
    {
        Source = source;
        _distance = distance;
        _previous = previous;
    }

    public static ShortestPaths Compute(Graph<string> graph, string source)
    {
        var distance = new Dictionary<string, int> { [source] = 0 };
        var previous = new Dictionary<string, string>();

        var comparer = Comparer<(int Distance, string Name)>.Create((x, y) =>
        {
            int byDistance = x.Distance.CompareTo(y.Distance);
            return byDistance != 0 ? byDistance : string.CompareOrdinal(x.Name, y.Name);
        });
        var queue = new PriorityQueue<string, (int Distance, string Name)>(comparer);
        queue.Enqueue(source, (0, source));

        while (queue.TryDequeue(out string? vertex, out (int Distance, string Name) priority))
        {
            int currentDistance = priority.Distance;

            if (currentDistance > distance[vertex])
            {
                continue;
            }

            foreach (Edge<string> edge in graph.Neighbors(vertex))
            {
                int candidate = currentDistance + edge.Weight;
                if (!distance.TryGetValue(edge.To, out int known) || candidate < known)
                {
                    distance[edge.To] = candidate;
                    previous[edge.To] = vertex;
                    queue.Enqueue(edge.To, (candidate, edge.To));
                }
            }
        }

        return new ShortestPaths(source, distance, previous);
    }

    public bool IsReachable(string target) => _distance.ContainsKey(target);

    public int DistanceTo(string target) => _distance[target];

    public List<string> PathTo(string target)
    {
        var path = new List<string> { target };
        string current = target;

        while (current != Source)
        {
            current = _previous[current];
            path.Add(current);
        }

        path.Reverse();
        return path;
    }
}