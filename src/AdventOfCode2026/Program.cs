using AdventOfCode2026.Days;
using System.Reflection;
using System.Reflection.Metadata;

namespace AdventOfCode2026
{
    internal class Program
    {
        private static readonly Dictionary<int, IAdventChallenge> _challenges = GetChallenges();

        public static void Main(string[] args)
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
                    throw new InvalidOperationException($"{type.Name} has [AdventOfCodeDay] but it must be a concrete class implementing IAdventChallenge.");

                if (Activator.CreateInstance(type) is not IAdventChallenge challenge)
                    throw new InvalidOperationException($"Failed to create {type.Name}.");

                if (!challenges.TryAdd(attribute.Day, challenge))
                    throw new InvalidOperationException($"Duplicate Advent of Code challenge for Day {attribute.Day} ({type.Name}).");
            }

            return challenges;
        }
    }
}
