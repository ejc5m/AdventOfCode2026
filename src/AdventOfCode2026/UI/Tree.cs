using System.Diagnostics;

namespace AdventOfCode2026.UI;

public class Tree
{
    private Stopwatch _watch = Stopwatch.StartNew();
    private int _left;
    private int _top;
    RNG _rand = new();

    public void Update()
    {
        if (_watch.ElapsedMilliseconds > 1000)
        {
            _watch.Restart();
            Console.SetCursorPosition(_left, _top);
            _rand = new();
            DrawTree();
        }
    }

    public void DrawTree()
    {
        foreach (char @char in Strings.Tree)
        {
            if (@char is 'o')
                Console.ForegroundColor = _rand.Next(0, 5) switch
                {
                    0 => ConsoleColor.Red,
                    1 => ConsoleColor.Blue,
                    2 => ConsoleColor.Yellow,
                    3 => ConsoleColor.DarkCyan,
                    _ => ConsoleColor.Magenta,
                };

            ConsoleColor defaultColor = Console.ForegroundColor;
            Console.ForegroundColor = @char switch
            {
                '*' => ConsoleColor.Yellow,
                '\\' or '/' or '^' => ConsoleColor.DarkGreen,
                '.' => ConsoleColor.Green,
                '[' or ']' or '_' => ConsoleColor.DarkYellow,
                _ => defaultColor,
            };

            Console.Write(@char);

            Console.ResetColor();
        }
        _rand.Reset();
    }

    public void SetPosition(int left, int top)
    {
        _left = left;
        _top = top;
    }
}
