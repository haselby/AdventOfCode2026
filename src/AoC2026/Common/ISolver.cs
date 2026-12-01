namespace AoC2026.Common;

public interface ISolver
{
    int Day { get; }
    string SolvePart1(string input);
    string SolvePart2(string input);
}