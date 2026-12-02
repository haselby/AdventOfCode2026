using AoC2026.Common;

namespace AoC2026.day01;

public sealed class Day01Solver : ISolver
{
    public int Day => 1;

    public string SolvePart1(string input)
    {
        string[] lines = ParseLines(input);
        IDAnalyzer iDAnalyzer = new(lines);
        iDAnalyzer.LoadInput();
        iDAnalyzer.PrintIdCounter();
        //iDAnalyzer.GetIdWithMaxOccurrences();
        return iDAnalyzer.GetTopThreeIdsWithMaxOccurrences().ToString();
    }

    public string SolvePart2(string input)
    {
        string[] lines = ParseLines(input);
        IDAnalyzer iDAnalyzer = new(lines);
        iDAnalyzer.LoadInput();
        return iDAnalyzer.GetThreeLeastCommonIds().ToString();
    }

    private static string[] ParseLines(string input) =>
        input.Replace("\r\n", "\n")
             .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}