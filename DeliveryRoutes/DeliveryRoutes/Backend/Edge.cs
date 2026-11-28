
namespace Backend;

public readonly record struct Edge<T>(T To, int Weight) where T : notnull;