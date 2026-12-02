using AoC2026.day01;

namespace AoC2026.Tests.day01;

public sealed class Day01Tests
{
    private const string SampleInput = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    [Fact]
    public void Part1_SampleInput_ReturnsExpected()
    {
        Day01Solver solver = new();

        string result = solver.SolvePart1(SampleInput);

        Assert.Equal("186276", result);
    }

    [Fact]
    public void Part2_SampleInput_ReturnsExpected()
    {
        Day01Solver solver = new();

        string result = solver.SolvePart2(SampleInput);

        Assert.Equal("193050", result);
    }
}