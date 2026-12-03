using AoC2026.Common;

namespace AoC2026.day02;

public sealed class Day02Solver : ISolver
{
    public int Day => 2;

    public string SolvePart1(string input)
    {
        string[] lines = ParseLines(input);
        char[] robotProgram = lines[0].ToCharArray();
        Robot robot = new('r', robotProgram);
        return robot.CalculateTotalDistance().ToString();
    }

    public string SolvePart2(string input)
    {
        string[] lines = ParseLines(input);
        return lines.Length.ToString();
    }

    private static string[] ParseLines(string input) =>
        input.Replace("\r\n", "\n")
             .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}