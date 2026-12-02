namespace AdventOfCode2026
{

    public abstract class Day
    {
        public static string InputDirectory { get; } =
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Inputs"));

        public int Number { get; internal set; }

        public string InputPath => Path.Combine(InputDirectory, $"Day{Number}Input.txt");

        protected string Input { get; private set; } = string.Empty;

        protected string[] Lines { get; private set; } = [];

        internal void LoadInput()
        {
            Input = File.ReadAllText(InputPath);
            Lines = File.ReadAllLines(InputPath);
        }

        public abstract object? Part1();

        public virtual object? Part2() => null;
    }
}
