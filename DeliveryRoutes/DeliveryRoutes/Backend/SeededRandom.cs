
namespace Backend;

public class SeededRandom
{
    private uint _state;

    public SeededRandom(uint seed)
    {
        _state = seed;
    }

    public int Next(int maxExclusive)
    {
        _state = unchecked(_state * 1664525u + 1013904223u);
        return (int)((_state >> 8) % (uint)maxExclusive);
    }
}