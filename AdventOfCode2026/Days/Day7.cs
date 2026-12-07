using System.Numerics;

namespace AdventOfCode2026.Days
{
    internal class Day7 : Day
    {
        public static List<NavPoint> NavPoints = new List<NavPoint>();

        public override object? Part1()
        {
            foreach (string line in Lines)
            {
                var parts1 = line.Split("is");
                NavPoint navPoint = new NavPoint() { Name = parts1[0].Trim() };

                if (parts1[1].Contains("at"))
                {
                    navPoint.Type = LocationType.Direct;
                    navPoint.Position = ParseVector(parts1[1].Split("at")[1].Trim());
                }
                if (parts1[1].Contains("between"))
                {
                    navPoint.Type = LocationType.Between;
                    var points = parts1[1].Split("between")[1].Trim().Split("and");
                    navPoint.BetweenPoints = (points[0].Trim(), points[1].Trim());
                }
                if (parts1[1].Contains("from"))
                {
                    navPoint.Type = LocationType.Translate;
                    var parts2 = parts1[1].Split("from");
                    navPoint.Translate = new KeyValuePair<string, Vector2>(parts2[1].Trim(), ParseVector(parts2[0].Trim()));
                }
                NavPoints.Add(navPoint);
            }

            return NavPoints.First(x => x.Name == "SHOVEL").CalculatePosition();
        }

        public override object? Part2()
        {
            return null;
            //return NavPoints.First(x => x.Name == "X").CalculatePosition();
        }

        public class NavPoint
        {
            public required string Name { get; set; }
            public LocationType Type { get; set; }
            public Vector2? Position { get; set; }
            public (string, string)? BetweenPoints { get; set; }
            public KeyValuePair<string, Vector2>? Translate { get; set; }

            public Vector2 CalculatePosition()
            {
                return Type switch
                {
                    LocationType.Direct => Position!.Value,
                    LocationType.Translate => NavPoints.First(x => x.Name == Translate?.Key).CalculatePosition() + Translate!.Value.Value,
                    LocationType.Between => (NavPoints.First(x => x.Name == BetweenPoints?.Item1).CalculatePosition() + NavPoints.First(x => x.Name == BetweenPoints?.Item2).CalculatePosition()) / 2,
                    _ => throw new Exception()
                };


            }
        }

        public enum LocationType
        {
            Direct,
            Translate,
            Between

        }
        public static Vector2 ParseVector(string input)
        {
            var parts = input.Split(',');
            return new Vector2(
                float.Parse(parts[0]),
                float.Parse(parts[1])
            );
        }
    }
}
