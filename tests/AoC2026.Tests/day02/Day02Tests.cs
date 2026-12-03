using AoC2026.day02;

namespace AoC2026.Tests.day02;

public sealed class Day02Tests
{
    private const string SampleInput1 = """
        roygbv
        """;

    private const string SampleInput2 = """
        vbgyor
        """;

    private const string SampleInput3 = """
        vvvvvv
        """;

    [Fact]
    public void Part1_SampleInput1_ReturnsExpected()
    {
        Day02Solver solver = new();

        string result = solver.SolvePart1(SampleInput1);

        Assert.Equal("11", result);
    }

    [Fact]
    public void Part1_SampleInput2_ReturnsExpected()
    {
        Day02Solver solver = new();

        string result = solver.SolvePart1(SampleInput2);

        Assert.Equal("30", result);
    }

    [Fact]
    public void Part1_SampleInput3_ReturnsExpected()
    {
        Day02Solver solver = new();

        string result = solver.SolvePart1(SampleInput3);

        Assert.Equal("35", result);
    }

    [Fact]
    public void Part2_SampleInput_ReturnsExpected()
    {
        Day02Solver solver = new();

        string result = solver.SolvePart2(SampleInput1);

        Assert.Equal("1", result);
    }
}