using AoC2026.day02;

namespace AoC2026.Tests.day02;

public sealed class Day02Tests
{
    private const string SampleInput = """
        example line 1
        example line 2
        """;

    [Fact]
    public void Part1_SampleInput_ReturnsExpected()
    {
        Day02Solver solver = new();

        string result = solver.SolvePart1(SampleInput);

        Assert.Equal("2", result);
    }

    [Fact]
    public void Part2_SampleInput_ReturnsExpected()
    {
        Day02Solver solver = new();

        string result = solver.SolvePart2(SampleInput);

        Assert.Equal("2", result);
    }
}