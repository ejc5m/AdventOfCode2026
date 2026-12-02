namespace AdventOfCode2026.Days;

[AdventOfCodeDay(2)]
public class AdventOfCodeDay2 : IAdventChallenge
{
    public const string Input = "rvgovgoggygrgovoogogoygoryryorgyyrrgoygggrvrrvroggrgyrgvoggrygroggrygovrogorggvvoorrggoggrvgoogrggrvyororroovrgvrgroggoyogggvorggyvrovyrrgrorvygggrgvrrgrgroggvvoggyvvrygrogygyyooyvgggogoggygrorooyogrvrggvrrggorogryorrrggogrrrrvyvrrorrrogoygvggvogorgrrvogygroyrygrvooggrrovvoryvorggvyyyrorrgyoorrorrgvrvoggroorovggrgvgrvrgorryogoygvvgoyrrorgrvgyvogorygyrgoorovorgrrrrroyggrvrggyggorgrorgrogvgrrgyrvvygrgyorororggrvyvyooorgggrrygryvoogygggrrryvoyorvvyrgrvogrgggggggovorgvrroyvgvorrrryggogryyoogvyogyrvrrrooogrvorgyogroyoroogroyvgvygovooggrrrrrovrrorggvrggggggyvyvgggoororoorryrgyrgrrvrygogoyggorgyrvgorrrgorgrggoogyyyvgyoroyyyroyogrrvrrggryryyoygogyygrrvrvgrororogvrgggyyvvoovyoryrgooyvyrooyvvogyvrgrrorovygovyoyovygygoygyvgyrvgryorvgrgyvyoogrryyrvrvgrrvrgogorrooooggroryyrgrvyogorrgyyyroyoooorvrooryvogororovyrgyovyggoorrrvgroororgvrvygrgoryrggyoggoggyroogvygooyoggorgovvvoorogvvrogrygrrvgyggorogryrogrovrgrgogygrvyggvyogrgrgogggygoorggovg\r\n";
    public string GetSolutionPart1()
    {
        int currentWaypointIndex = 0;
        int totalDistance = 0;
        var formatted = Input.ReplaceLineEndings("\n").Replace("\n", string.Empty);

        foreach (char instruction in formatted)
        {
            int distance = GetDistance(currentWaypointIndex, instruction);
            totalDistance += distance;
            currentWaypointIndex = (currentWaypointIndex + distance) % 6;
        }

        return totalDistance.ToString();
    }

    //THERES A CONSTANT TIME SOLUTION TO THIS WHATTT??
    public string GetSolutionPart2()
    {
        int currentWaypointIndex = 0;
        int totalDistance = 0;
        var formatted = Input.ReplaceLineEndings("\n").Replace("\n", string.Empty);

        var instructionIndexes = formatted.Select(InstructionToIndex).OrderBy((i) =>
        {
            if (i is 0) return i;
            return 6 - i;
        }).ToArray();

        foreach (int instructionIndex in instructionIndexes)
        {
            int distance = GetDistance(currentWaypointIndex, instructionIndex);
            totalDistance += distance;
            currentWaypointIndex = (currentWaypointIndex + distance) % 6;
        }

        return totalDistance.ToString();
    }

    private static int GetDistance(int waypointIndex, char instruction)
    {
        int desiredIndex = InstructionToIndex(instruction);
        return waypointIndex >= desiredIndex ? 6 - (waypointIndex - desiredIndex) : desiredIndex - waypointIndex;
    }

    private static int GetDistance(int waypointIndex, int desiredIndex)
    {
        return waypointIndex >= desiredIndex ? 6 - (waypointIndex - desiredIndex) : desiredIndex - waypointIndex;
    }

    //Could have just been "roygbv".IndexOf(instruction) 
    private static int InstructionToIndex(char instruction)
    {
        return instruction switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new InvalidOperationException(),
        };
    }
}