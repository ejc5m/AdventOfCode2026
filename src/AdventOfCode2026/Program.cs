using AdventOfCode2026.Days;
using AdventOfCode2026.UI;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Text;

namespace AdventOfCode2026
{
    internal class Program
    {
        private static readonly Dictionary<int, IAdventChallenge> _challenges = GetChallenges();
        private static RNG _rand = new();
        private static bool _uiNeedsUpdate = false;
        private static Tree _tree = new();

        static int _lastW = -1;
        static int _lastH = -1;
        static TimeSpan _tickInterval = TimeSpan.FromMilliseconds(33);
        static List<TuiElement> _elements = [];
        static readonly StringBuilder _sb = new();

        public static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Utils.EnableAnsiSupport();
            Console.WriteLine(Ansi.EnterAltBuffer + Ansi.HideCursor);

            using var timer = new PeriodicTimer(_tickInterval);

            try
            {
                int w = Console.WindowWidth;
                int h = Console.WindowHeight;
                while (true)
                {
                    if (w != _lastW || h != _lastH)
                    {
                        _lastW = w;
                        _lastH = h;

                        _sb.ClearScreen();
                        foreach (var element in _elements) element.Invalidate();
                    }

                    while (Console.KeyAvailable)
                    {
                        var key = Console.ReadKey(intercept: true);
                        if (key.Key == ConsoleKey.Escape) return;

                        foreach (var element in _elements)
                        {
                            //return book ; break maybe
                            element.HandleKey(key);
                        }
                    }

                    foreach (var element in _elements)
                    {
                        element.Update(_tickInterval);
                        element.RenderIfDirty(_sb);
                    }

                    if (_sb.Length > 0)
                    {
                        Console.Write(_sb.ToString());
                        _sb.Clear();
                    }

                    await timer.WaitForNextTickAsync();
                }
            }
            finally
            {
                Console.WriteLine(Ansi.ShowCursor + Ansi.ExitAltBuffer);
            }
        }

        private static void RenderUI()
        {
            
        }

        private static Dictionary<int, IAdventChallenge> GetChallenges()
        {
            Dictionary<int, IAdventChallenge> challenges = [];

            foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
            {
                var attribute = type.GetCustomAttribute<AdventOfCodeDayAttribute>(inherit: false);
                if (attribute is null) continue;

                if (!typeof(IAdventChallenge).IsAssignableFrom(type) || type.IsAbstract)
                    throw new InvalidOperationException($"{type.Name} has AdventOfCodeDay Attribute but it must be a concrete class implementing IAdventChallenge.");

                if (Activator.CreateInstance(type) is not IAdventChallenge challenge)
                    throw new InvalidOperationException($"Failed to create {type.Name}.");

                if (!challenges.TryAdd(attribute.Day, challenge))
                    throw new InvalidOperationException($"Duplicate Advent of Code challenge for Day {attribute.Day} ({type.Name}).");
            }

            return challenges;
        }

       
    }
}
