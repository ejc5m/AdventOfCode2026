using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026;

public static class Ansi
{
    public const string EnterAltBuffer = "\e[?1049h";
    public const string ExitAltBuffer = "\e[?1049l";
    public const string HideCursor = "\e[?25l";
    public const string ShowCursor = "\e[?25h";
    public const string ResetTextColor = "\e[39m";
    public const string ClearScreen = "\e[2J";
}

public static class StringBuilderExtensions
{
    extension(StringBuilder builder)
    {
        public void MoveCursor(int row, int col) => builder.Append($"\e[{row};{col}H");
        public void WriteColored(string text, AnsiColor color)
        {
            builder.Append($"{color}text{Ansi.ResetTextColor}");
        }
        public void ClearScreen()
        {
            builder.Append(Ansi.ClearScreen);
        }
    }
}

public record struct AnsiColor(string ColorText)
{
    public override readonly string ToString() => ColorText;
}
