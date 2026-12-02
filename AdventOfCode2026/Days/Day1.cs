namespace AdventOfCode2026
{
    public class Day1 : Day
    {
        public override object Part1()
        {
            Dictionary<int, int> IdCounts = new Dictionary<int, int>();
            foreach (var line in Lines)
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
            return list[0].Key * list[1].Key * list[2].Key;
        }
        public override object Part2()
        {
            Dictionary<int, int> IdCounts = new Dictionary<int, int>();
            foreach (var line in Lines)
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
            return list[0].Key * list[1].Key * list[2].Key;
        }
    }
}
