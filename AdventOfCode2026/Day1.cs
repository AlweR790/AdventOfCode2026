namespace AdventOfCode2026
{
    public static class Day1
    {
        public static string InputFile = "../../../Inputs/Day1Input.txt";
        public static void Run()
        {
            Console.WriteLine("Running Day 1 Challenge...");
            Console.WriteLine(Part1());
            Console.WriteLine(Part2());
            Console.WriteLine("Day 1 Challenge Complete.");
        }

        public static string Part1()
        {
            Dictionary<int, int> IdCounts = new Dictionary<int, int>();
            foreach (var line in File.ReadLines(InputFile))
            {
                int id = int.Parse(line);
                if (IdCounts.ContainsKey(id))
                {
                    IdCounts[id]++;
                }
                else
                {
                    IdCounts[id] = 1;
                }
            }
            var list = IdCounts.OrderByDescending(x => x.Value).ToList();
            return "Part 1 Solution: " + list[0].Key * list[1].Key * list[2].Key;
        }
        public static string Part2()
        {
            Dictionary<int, int> IdCounts = new Dictionary<int, int>();
            foreach (var line in File.ReadLines(InputFile))
            {
                int id = int.Parse(line);
                if (IdCounts.ContainsKey(id))
                {
                    IdCounts[id]++;
                }
                else
                {
                    IdCounts[id] = 1;
                }
            }
            var list = IdCounts.OrderBy(x => x.Value).ToList();
            return "Part 1 Solution: " + list[0].Key * list[1].Key * list[2].Key;
        }

    }
}
