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
            var solved = new Dictionary<string, Equation>();

            foreach (string line in Lines)
            {
                var eq = ParseEquation(line);

                foreach (var name in eq.Coeffs.Keys.ToList())
                    if (eq.Coeffs.TryGetValue(name, out double f) && solved.TryGetValue(name, out var known))
                        eq.SubtractScaled(known, f);

                if (eq.Coeffs.Count == 0) continue;

                string pivot = eq.Coeffs.Keys.First();
                eq.Divide(eq.Coeffs[pivot]);

                foreach (var other in solved.Values)
                    if (other.Coeffs.TryGetValue(pivot, out double g))
                        other.SubtractScaled(eq, g);

                solved[pivot] = eq;
            }

            var x = solved["X"];
            return new Vector2((float)Math.Round(x.Rx), (float)Math.Round(x.Ry));
        }

        public class Equation
        {
            public Dictionary<string, double> Coeffs = [];
            public double Rx, Ry;

            public void Add(string name, double c)
            {
                Coeffs[name] = Coeffs.GetValueOrDefault(name) + c;
                if (Math.Abs(Coeffs[name]) == 0)
                    Coeffs.Remove(name);
            }

            public void SubtractScaled(Equation other, double factor)
            {
                foreach (var (name, c) in other.Coeffs)
                    Add(name, -factor * c);
                Rx -= factor * other.Rx;
                Ry -= factor * other.Ry;
            }

            public void Divide(double d)
            {
                foreach (var name in Coeffs.Keys.ToList())
                    Coeffs[name] /= d;
                Rx /= d;
                Ry /= d;
            }
        }

        public static Equation ParseEquation(string line)
        {
            var eq = new Equation();
            var parts = line.Split(" is ");
            string rest = parts[1].Trim();
            eq.Add(parts[0].Trim(), 1);

            if (rest.StartsWith("at "))
            {
                var v = ParseVector(rest.Substring(3).Trim());
                eq.Rx = v.X;
                eq.Ry = v.Y;
            }
            else if (rest.StartsWith("between "))
            {
                var pts = rest.Substring(8).Split(" and ");
                eq.Add(pts[0].Trim(), -0.5);
                eq.Add(pts[1].Trim(), -0.5);
            }
            else
            {
                var p = rest.Split(" from ");
                var v = ParseVector(p[0].Trim());
                eq.Add(p[1].Trim(), -1);
                eq.Rx = v.X;
                eq.Ry = v.Y;
            }
            return eq;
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
