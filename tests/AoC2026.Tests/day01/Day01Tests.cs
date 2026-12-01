using AoC2026.day01;

namespace AoC2026.Tests.day01;

public sealed class Day01Tests
{
    private const string SampleInput = """
        example line 1
        example line 2
        """;

    [Fact]
    public void Part1_SampleInput_ReturnsExpected()
    {
        Day01Solver solver = new();

        string result = solver.SolvePart1(SampleInput);

        Assert.Equal("2", result);
    }

    [Fact]
    public void Part2_SampleInput_ReturnsExpected()
    {
        Day01Solver solver = new();

        string result = solver.SolvePart2(SampleInput);

        Assert.Equal("2", result);
    }
}