using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026;

public struct RNG
{
    private int _initialSeed;
    private uint _state;

    public RNG()
    {
        _initialSeed = Random.Shared.Next();
        _state = _initialSeed == 0 ? 42 : (uint)_initialSeed;
    }

    public void Reset()
    {
        _state = _initialSeed == 0 ? 42 : (uint)_initialSeed;
    }

    public int Next(int min, int max)
    {
        uint x = _state;
        x ^= x << 13;
        x ^= x >> 17;
        x ^= x << 5;
        _state = x;

        return (int)(min + (x % (uint)(max - min)));
    }
}
