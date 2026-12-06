using System.Numerics;

namespace AdventOfCode2026.Days
{
    public class Day6 : Day
    {
        List<LightNode> nodes = [];
        List<LightNode> corners = [];
        List<LightNode> sides = [];
        List<LightNode> centres = [];
        int[,]? grid;

        public override object? Part1()
        {
            foreach (var line in Input.Split("\r\n"))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                var parts = line.Split("-");
                LightNode current;
                if (!nodes.Exists(x => x.Id == int.Parse(parts[0])))
                {
                    current = new LightNode { Id = int.Parse(parts[0]), Neighbours = [] };
                    nodes.Add(current);
                }
                else
                {
                    current = nodes.Find(x => x.Id == int.Parse(parts[0]))!;
                }
                var connected = parts[1].Split(",");
                foreach (var connection in connected)
                {
                    LightNode conn;
                    if (!nodes.Exists(x => x.Id == int.Parse(connection)))
                    {
                        conn = new LightNode() { Id = int.Parse(connection), Neighbours = [] };
                        conn.Neighbours.Add(current);
                        nodes.Add(conn);
                    }
                    else
                    {
                        nodes.Find(x => x.Id == int.Parse(connection))!.Neighbours.Add(current);

                    }
                    current.Neighbours.Add(nodes.Find(x => x.Id == int.Parse(connection))!);
                }
            }
            corners = [.. nodes.Where(x => x.Neighbours.Count == 2)];
            sides = [.. nodes.Where(x => x.Neighbours.Count == 3)];
            centres = [.. nodes.Where(x => x.Neighbours.Count == 4)];

            int sideLength = (sides.Count / 4) + 2;

            grid = new int[sideLength, sideLength];

            grid[0, 0] = corners[0].Id;
            corners.Remove(corners[0]);

            for (int i = 1; i < sideLength - 1; i++)
            {
                grid[0, i] = sides.Find(x => x.Neighbours.Exists(y => y.Id == grid[0, i - 1]))!.Id;
                sides.Remove(sides.Find(x => x.Neighbours.Exists(y => y.Id == grid[0, i - 1]))!);
            }
            grid[0, sideLength - 1] = corners.First(x => x.Neighbours.Exists(y => y.Id == grid[0, sideLength - 2]))!.Id;
            corners.Remove(corners.First(x => x.Neighbours.Exists(y => y.Id == grid[0, sideLength - 2]))!);

            for (int i = 1; i < sideLength - 1; i++)
            {
                grid[i, 0] = sides.Find(x => x.Neighbours.Exists(y => y.Id == grid[i - 1, 0]))!.Id;
                sides.Remove(sides.Find(x => x.Neighbours.Exists(y => y.Id == grid[i - 1, 0]))!);
            }
            grid[sideLength - 1, 0] = corners.First(x => x.Neighbours.Exists(y => y.Id == grid[sideLength - 2, 0]))!.Id;
            corners.Remove(corners.First(x => x.Neighbours.Exists(y => y.Id == grid[sideLength - 2, 0]))!);

            for (int i = 1; i < sideLength - 1; i++)
            {
                grid[sideLength - 1, i] = sides.Find(x => x.Neighbours.Exists(y => y.Id == grid[sideLength - 1, i - 1]))!.Id;
                sides.Remove(sides.Find(x => x.Neighbours.Exists(y => y.Id == grid[sideLength - 1, i - 1]))!);
            }
            grid[sideLength - 1, sideLength - 1] = corners.First(x => x.Neighbours.Exists(y => y.Id == grid[sideLength - 1, sideLength - 2]))!.Id;
            corners.Remove(corners.First(x => x.Neighbours.Exists(y => y.Id == grid[sideLength - 1, sideLength - 2]))!);

            for (int i = 1; i < sideLength - 1; i++)
            {
                grid[i, sideLength - 1] = sides.Find(x => x.Neighbours.Exists(y => y.Id == grid[i - 1, sideLength - 1]))!.Id;
                sides.Remove(sides.Find(x => x.Neighbours.Exists(y => y.Id == grid[i - 1, sideLength - 1]))!);
            }

            for (int i = 1; i < sideLength - 1; i++)
            {
                for (int j = 1; j < sideLength - 1; j++)
                {
                    var up = nodes.Find(x => x.Id == grid[i - 1, j]);
                    var left = nodes.Find(x => x.Id == grid[i, j - 1]);

                    grid[i, j] = centres.Find(x => x.Neighbours.Exists(y => y.Id == up!.Id) && x.Neighbours.Exists(y => y.Id == left!.Id))!.Id;
                    centres.Remove(centres.Find(x => x.Neighbours.Exists(y => y.Id == up!.Id) && x.Neighbours.Exists(y => y.Id == left!.Id))!);
                }
            }

            return grid[sideLength / 2, sideLength / 2];
        }

        public override object? Part2()
        {
            Vector2 coord1 = new Vector2(47, 30);
            Vector2 coord2 = new Vector2(29, 59);
            Vector2 coord3 = new Vector2(56, 35);

            Vector2 vec1to2 = Vector2.Normalize(coord2 - coord1);
            Vector2 vec3to2 = Vector2.Normalize(coord2 - coord3);

            for (int f = 0; f < 2; f++)
            {
                for (int r = 0; r < 4; r++)
                {
                    Vector2 gridPoint1 = new Vector2();
                    Vector2 gridPoint2 = new Vector2();
                    Vector2 gridPoint3 = new Vector2();

                    Vector2 gridPoint2026 = new Vector2();

                    for (int i = 0; i < grid.GetLength(0); i++)
                    {
                        for (int j = 0; j < grid.GetLength(1); j++)
                        {
                            if (grid[i, j] == 1)
                                gridPoint1 = new Vector2(i, j);
                            if (grid[i, j] == 2)
                                gridPoint2 = new Vector2(i, j);
                            if (grid[i, j] == 3)
                                gridPoint3 = new Vector2(i, j);
                            if (grid[i, j] == 2026)
                                gridPoint2026 = new Vector2(i, j);

                        }
                    }
                    Vector2 gridvec1to2 = Vector2.Normalize(gridPoint2 - gridPoint1);
                    Vector2 gridvec3to2 = Vector2.Normalize(gridPoint2 - gridPoint3);

                    if (gridvec1to2 == vec1to2 && gridvec3to2 == vec3to2)
                    {
                        Vector2 translateVector = coord1 - gridPoint1;
                        Vector2 translated2026 = gridPoint2026 + translateVector;
                        return $"{translated2026.X},{translated2026.Y}";
                    }

                    grid = RotateClockwise(grid);
                }
                grid = RotateClockwise(grid!);
                grid = FlipVertical(grid);
            }

            return null;
        }

        public static void PrintGrid(int[,] grid)
        {
            for (int i = 0; i < grid.GetLength(0); i++)
            {
                for (int j = 0; j < grid.GetLength(1); j++)
                {
                    Console.Write(grid[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
        private static int[,] RotateClockwise(int[,] source)
        {
            int height = source.GetLength(0);
            int width = source.GetLength(1);
            var result = new int[width, height];

            for (int row = 0; row < height; row++)
            {
                for (int col = 0; col < width; col++)
                {
                    result[col, height - 1 - row] = source[row, col];
                }
            }

            return result;
        }

        private static int[,] FlipVertical(int[,] source)
        {
            int height = source.GetLength(0);
            int width = source.GetLength(1);
            var result = new int[height, width];

            for (int row = 0; row < height; row++)
            {
                for (int col = 0; col < width; col++)
                {
                    result[height - 1 - row, col] = source[row, col];
                }
            }

            return result;
        }
    }
    public class LightNode
    {
        public int Id { get; set; }
        public List<LightNode> Neighbours { get; set; } = [];
    }
}