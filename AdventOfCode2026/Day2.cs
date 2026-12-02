namespace AdventOfCode2026
{
    public static class Day2
    {
        public static string InputFile = "../../../Inputs/Day2Input.txt";
        public static void Run()
        {
            Console.WriteLine("Running Day 2 Challenge...");
            Console.WriteLine(Part1());
            Console.WriteLine(Part2());
            Console.WriteLine("Day 2 Challenge Complete.");
        }
        public static string Part1()
        {
            string input = File.ReadAllText(InputFile).Trim();
            var program = input.ToCharArray();
            char prev = 'r';
            int totalLength = 0;
            for (int i = 0; i < program.Length; i++)
            {
                totalLength += GetPathLength(prev, program[i]);
                prev = program[i];
            }

            return $"Part 1 Solution: {totalLength}";
        }
        public static string Part2()
        {
            string input = File.ReadAllText(InputFile).Trim();
            var program = input.ToCharArray();
            var CharCounts = new Dictionary<char, int>();
            var totalLength = 0;
            var lastChar = 'r';
            foreach (char ch in program)
            {
                if (CharCounts.ContainsKey(ch))
                {
                    CharCounts[ch]++;
                }

                else
                {
                    CharCounts[ch] = 1;
                }
            }

            while (CharCounts.Count > 0)
            {
                var path = GetLongest(lastChar);
                int y = 0;
                while (y < path.Length)
                {
                    if (CharCounts.ContainsKey(path[y]))
                    {
                        totalLength += GetPathLength(lastChar, path[y]);
                        totalLength += (CharCounts[path[y]] - 1) * 6;
                        CharCounts.Remove(path[y]);
                        lastChar = path[y];
                        break;
                    }
                    else
                    {
                        y++;
                    }
                }
            }

            return $"Part 2 Solution: {totalLength}";

        }

        private static int GetPathLength(char start, char end)
        {
            string path = "roygbvroygbv";
            for (int i = 0; i < path.Length; i++)
            {
                if (path[i] == start)
                {
                    int j = i + 1;
                    int length = 1;
                    while (path[j] != end)
                    {
                        j++;
                        length++;
                    }
                    return length;
                }
            }
            return 0;
        }

        private static string GetLongest(char start)
        {
            string path = "roygbvroygbv";
            string longest = string.Empty;
            for (int i = 0; i < path.Length; i++)
            {
                if (path[i] == start)
                {
                    int j = i + 1;
                    while (path[j] != start)
                    {
                        longest = path[j] + longest;
                        j++;
                    }

                    return start + longest;
                }
            }
            return string.Empty;
        }
    }
}
