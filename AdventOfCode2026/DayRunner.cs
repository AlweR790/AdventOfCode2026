using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AdventOfCode2026
{
    public static partial class DayRunner
    {
        [GeneratedRegex(@"^Day(\d+)$")]
        private static partial Regex DayNameRegex();

        private delegate object? PartFunc(Day day);

        private static readonly (string Name, PartFunc Run)[] Parts =
        [
            ("Part 1", d => d.Part1()),
            ("Part 2", d => d.Part2()),
        ];

        public static IReadOnlyDictionary<int, Type> Days { get; } = DiscoverDays();

        private static Dictionary<int, Type> DiscoverDays()
        {
            var days = new Dictionary<int, Type>();
            foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
            {
                if (type.IsAbstract || !type.IsSubclassOf(typeof(Day))) continue;

                var match = DayNameRegex().Match(type.Name);
                if (match.Success)
                    days[int.Parse(match.Groups[1].Value)] = type;
            }
            return days;
        }

        public static TimeSpan Run(int number)
        {
            var day = Prepare(number);
            if (day == null) return TimeSpan.Zero;

            var total = TimeSpan.Zero;
            foreach (var (name, run) in Parts)
            {
                var sw = Stopwatch.StartNew();
                object? result;
                try
                {
                    result = run(day);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  {name}: ERROR {ex.GetType().Name}: {ex.Message}");
                    continue;
                }
                sw.Stop();

                if (result == null)
                {
                    Console.WriteLine($"  {name}: not solved yet");
                    continue;
                }
                total += sw.Elapsed;
                Console.WriteLine($"  {name}: {result}   [{Format(sw.Elapsed)}]");
            }
            Console.WriteLine($"  Total (without input): {Format(total)}");
            return total;
        }

        public static void RunAll()
        {
            var grandTotal = TimeSpan.Zero;
            foreach (var number in Days.Keys.Order())
            {
                grandTotal += Run(number);
                Console.WriteLine();
            }
            Console.WriteLine($"All days total (without input): {Format(grandTotal)}");
        }

        public static void Benchmark(int number, int iterations)
        {
            var day = Prepare(number);
            if (day == null) return;

            Console.WriteLine($"  Benchmark: {iterations}x per part");
            foreach (var (name, run) in Parts)
            {
                object? result;
                try
                {
                    result = run(day);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  {name}: ERROR {ex.GetType().Name}: {ex.Message}");
                    continue;
                }

                if (result == null)
                {
                    Console.WriteLine($"  {name}: not solved yet");
                    continue;
                }

                var times = new double[iterations];
                for (int i = 0; i < iterations; i++)
                {
                    var sw = Stopwatch.StartNew();
                    run(day);
                    sw.Stop();
                    times[i] = sw.Elapsed.TotalMilliseconds;
                }
                Array.Sort(times);
                Console.WriteLine($"  {name}: {result}");
                Console.WriteLine($"    min {times[0]:F3} ms | avg {times.Average():F3} ms | median {times[iterations / 2]:F3} ms");
            }
        }

        private static Day? Prepare(int number)
        {
            if (!Days.TryGetValue(number, out var type))
            {
                Console.WriteLine($"Day {number} does not exist.");
                return null;
            }

            var day = (Day)Activator.CreateInstance(type)!;
            day.Number = number;

            Console.WriteLine($"=== Day {number} ===");

            if (!File.Exists(day.InputPath))
            {
                Directory.CreateDirectory(Day.InputDirectory);
                File.WriteAllText(day.InputPath, string.Empty);
                Console.WriteLine($"  Created empty input file, paste the puzzle input into it:");
                Console.WriteLine($"  {day.InputPath}");
                return null;
            }
            if (new FileInfo(day.InputPath).Length == 0)
            {
                Console.WriteLine($"  Input file is empty, paste the puzzle input into it:");
                Console.WriteLine($"  {day.InputPath}");
                return null;
            }

            var sw = Stopwatch.StartNew();
            day.LoadInput();
            sw.Stop();
            Console.WriteLine($"  Input loaded   [{Format(sw.Elapsed)}]");
            return day;
        }

        private static string Format(TimeSpan t) =>
            t.TotalMilliseconds < 1 ? $"{t.TotalMicroseconds:F0} µs"
            : t.TotalSeconds < 1 ? $"{t.TotalMilliseconds:F2} ms"
            : $"{t.TotalSeconds:F2} s";
    }
}
