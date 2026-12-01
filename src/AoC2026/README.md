Here is a concise `README.md` tailored to your setup.

```markdown
# Advent of Code 2026

Solutions for [Advent of Code 2026](https://adventofcode.com/2026) written in C# on **.NET 11** with **xUnit** tests, organized for **VS Code**.

## Directory Structure


AdventOfCode2026/
├── .vscode/
│   ├── launch.json               # Debug configs for app and tests
│   └── tasks.json                # Build and test tasks
├── src/
│   └── AoC2026/
│       ├── AoC2026.csproj        # Console app (.NET 11)
│       ├── Program.cs            # Entry point / puzzle runner
│       ├── Common/               # Shared grids, parsing, math, and helpers
│       ├── day01/
│       │   ├── Day01Solver.cs
│       │   └── input.txt         # Real puzzle input (gitignored)
│       └── day02/ ...
├── tests/
│   └── AoC2026.Tests/
│       ├── AoC2026.Tests.csproj  # xUnit test project
│       ├── day01/
│       │   ├── Day01Tests.cs     # Unit tests for Part 1 & Part 2
│       │   └── sample.txt        # Example input (gitignored)
│       └── day02/ ...
├── AdventOfCode2026.slnx
├── Directory.Build.props         # Shared net11.0 settings & .txt copy rules
└── .gitignore

```

## Setup & Usage

### Prerequisites

* [.NET 11 SDK](https://dotnet.microsoft.com/)
* [Visual Studio Code](https://code.visualstudio.com/) with the **C# Dev Kit** extension

### Run Tests

Run all xUnit tests from the repository root:

```bash
dotnet test

```

Run tests for a single day (for example, `day01`):

```bash
dotnet test --filter "FullyQualifiedName~day01"

```

### Run a Puzzle Solution

Execute the console application from the repository root:

```bash
dotnet run --project src/AoC2026

```

### Adding a New Day (`dayXX`)

1. Create `src/AoC2026/dayXX/` and add `DayXXSolver.cs` plus your puzzle `input.txt`.
2. Create `tests/AoC2026.Tests/dayXX/` and add `DayXXTests.cs` (and optional `sample.txt`).
3. Add `[Fact]` test methods in `DayXXTests.cs` to verify Part 1 and Part 2 against the puzzle examples before running against `input.txt`.

> **Note:** `**/input.txt` and `**/sample.txt` are excluded in `.gitignore` to respect Advent of Code input distribution guidelines.
