using AdventOfCode2026;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Advent of Code 2026");
        Console.WriteLine("-------------------");

        while (true)
        {
            Console.WriteLine($"Available days: {string.Join(", ", DayRunner.Days.Keys.Order())}");
            Console.Write("Select day / last / all / bench <day> [N] (empty = exit): ");
            var line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) return;

            Execute(line.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            Console.WriteLine("-------------------");
        }
    }

    private static void Execute(string[] input)
    {
        switch (input[0].ToLowerInvariant())
        {
            case "all":
                DayRunner.RunAll();
                break;

            case "last":
                if (DayRunner.Days.Count == 0) Console.WriteLine("No days found.");
                else DayRunner.Run(DayRunner.Days.Keys.Max());
                break;

            case "bench":
                if (input.Length < 2 || !int.TryParse(input[1], out var benchDay))
                {
                    Console.WriteLine("Usage: bench <day> [iterations]");
                    break;
                }
                int iterations = input.Length > 2 && int.TryParse(input[2], out var n) && n > 0 ? n : 20;
                DayRunner.Benchmark(benchDay, iterations);
                break;

            default:
                if (int.TryParse(input[0], out var day)) DayRunner.Run(day);
                else Console.WriteLine("Invalid input. Please try again.");
                break;
        }
    }
}
