using System.Diagnostics;
using System.Reflection;
using AoC2026.Common;

List<ISolver> solvers = Assembly.GetExecutingAssembly()
    .GetTypes()
    .Where(t => typeof(ISolver).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface)
    .Select(t => Activator.CreateInstance(t) as ISolver)
    .OfType<ISolver>()
    .OrderBy(s => s.Day)
    .ToList();

if (solvers.Count == 0)
{
    Console.WriteLine("No ISolver implementations found.");
    return;
}

ISolver solver = args.Length > 0 && int.TryParse(args[0], out int requestedDay)
    ? solvers.FirstOrDefault(s => s.Day == requestedDay)
      ?? throw new ArgumentException($"No solver found for day {requestedDay:D2}.")
    : solvers.Last();

string folderName = $"day{solver.Day:D2}";
string inputPath = Path.Combine(AppContext.BaseDirectory, folderName, "input.txt");

if (!File.Exists(inputPath))
{
    Console.WriteLine($"Input file not found: {inputPath}");
    Console.WriteLine($"Add your puzzle input to src/AoC2026/{folderName}/input.txt and try again.");
    return;
}

string input = File.ReadAllText(inputPath);

Console.WriteLine($"=== Advent of Code 2026 - Day {solver.Day:D2} ===");

RunPart("Part 1", () => solver.SolvePart1(input));
RunPart("Part 2", () => solver.SolvePart2(input));

static void RunPart(string label, Func<string> action)
{
    Stopwatch sw = Stopwatch.StartNew();
    string result = action();
    sw.Stop();
    Console.WriteLine($"{label}: {result} ({sw.Elapsed.TotalMilliseconds:F2} ms)");
}
