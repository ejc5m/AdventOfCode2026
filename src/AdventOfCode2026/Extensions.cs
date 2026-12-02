using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026;

public static class Extensions
{
    public static int GetLineCount(this string str)
    {
        return str.ReplaceLineEndings("\n").AsSpan().Count("\n") + 1;
    }

    public static int GetMaxWidth(this string str)
    {
        string[] parts = str.ReplaceLineEndings("\n").Split("\n");
        int maxWidth = 0;
        foreach (var part in parts)
            maxWidth = Math.Max(maxWidth, part.Length);
        return maxWidth;
    }
}
