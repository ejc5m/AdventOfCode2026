namespace AdventOfCode2026;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class AdventOfCodeDayAttribute(int day) : Attribute
{
    public int Day = day;
}
