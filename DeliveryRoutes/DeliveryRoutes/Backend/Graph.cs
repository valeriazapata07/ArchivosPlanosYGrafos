
namespace Backend;

public class Graph<T> where T : notnull
{
    private readonly Dictionary<T, List<Edge<T>>> _adjacency = new();

    public int VertexCount => _adjacency.Count;

    public int EdgeCount { get; private set; }

    public IEnumerable<T> Vertices => _adjacency.Keys;

    public bool HasVertex(T vertex) => _adjacency.ContainsKey(vertex);

    public void AddVertex(T vertex)
    {
        if (!_adjacency.ContainsKey(vertex))
        {
            _adjacency[vertex] = new List<Edge<T>>();
        }
    }

    public void AddEdge(T source, T target, int weight)
    {
        AddVertex(source);
        AddVertex(target);
        _adjacency[source].Add(new Edge<T>(target, weight));
        EdgeCount++;
    }

    public IReadOnlyList<Edge<T>> Neighbors(T vertex) => _adjacency[vertex];
}