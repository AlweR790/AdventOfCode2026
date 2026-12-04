namespace AdventOfCode2026.Days
{
    public class Day3 : Day
    {

        public override object? Part1()
        {
            char[][] grid = Lines
                        .Select(s => s.ToCharArray())
                        .ToArray();

            int foundSquares = 0;

            for (int i = 0; i < grid.Length; i++)
            {
                for (int j = 0; j < grid[i].Length; j++)
                {
                    if (grid[i][j] == '#')
                    {
                        for (int k = 1; k + i < grid.Length && k + j < grid[i].Length; k++)
                        {
                            if (grid[i + k][j] == '#' && grid[i][j + k] == '#' && grid[i + k][j + k] == '#')
                                foundSquares++;
                        }

                    }
                }
            }

            return foundSquares;
        }

        public override object? Part2()
        {
            char[][] grid = Lines
                            .Select(s => s.ToCharArray())
                            .ToArray();

            int foundSquares = (int)Part1()!;

            for (int horizontal = 0; horizontal < grid.Length; horizontal++)
            {
                for (int vertical = 0; vertical < grid[horizontal].Length; vertical++)
                {
                    if (grid[horizontal][vertical] == '#')
                    {
                        int maxLength = Math.Min(
                            grid.Length - horizontal - 1,
                            grid[horizontal].Length - 1);

                        for (int length = 1; length <= maxLength; length++)
                        {
                            for (int angle = 1; angle < length; angle++)
                            {
                                int horizontalEdge = length - angle;
                                int edge1Row = horizontal + horizontalEdge;
                                int edge1Column = vertical + angle;
                                int edge2Row = horizontal + angle;
                                int edge2Column = vertical - horizontalEdge;
                                int edge3Row = horizontal + length;
                                int edge3Column = vertical + angle - horizontalEdge;

                                if (!(edge1Row < grid.Length && edge1Column < grid[edge1Row].Length &&
                                    edge2Row < grid.Length && edge2Column >= 0 && edge2Column < grid[edge2Row].Length &&
                                    edge3Row < grid.Length && edge3Column >= 0 && edge3Column < grid[edge3Row].Length))
                                {
                                    continue;
                                }

                                char edge1 = grid[edge1Row][edge1Column];
                                char edge2 = grid[edge2Row][edge2Column];
                                char edge3 = grid[edge3Row][edge3Column];

                                if (edge1 == '#' && edge2 == '#' && edge3 == '#')
                                    foundSquares++;
                            }
                        }
                    }
                }

            }
            return foundSquares;
        }
    }
}
