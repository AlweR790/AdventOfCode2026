namespace AdventOfCode2026
{
    public class Day2 : Day
    {
        public override object Part1()
        {
            string input = Input.Trim();
            var program = input.ToCharArray();
            char prev = 'r';
            int totalLength = 0;
            for (int i = 0; i < program.Length; i++)
            {
                totalLength += GetPathLength(prev, program[i]);
                prev = program[i];
            }

            return totalLength;
        }
        public override object Part2()
        {
            string input = Input.Trim();
            var program = input.ToCharArray();
            var charCounts = new Dictionary<char, int>();
            var totalLength = 0;
            var lastChar = 'r';
            foreach (char ch in program)
            {
                if (charCounts.ContainsKey(ch))
                {
                    charCounts[ch]++;
                }

                else
                {
                    charCounts[ch] = 1;
                }
            }

            while (charCounts.Count > 0)
            {
                var path = GetLongest(lastChar);
                int y = 0;
                while (y < path.Length)
                {
                    if (charCounts.ContainsKey(path[y]))
                    {
                        totalLength += GetPathLength(lastChar, path[y]);
                        totalLength += (charCounts[path[y]] - 1) * 6;
                        charCounts.Remove(path[y]);
                        lastChar = path[y];
                        break;
                    }
                    else
                    {
                        y++;
                    }
                }
            }

            return totalLength;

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
