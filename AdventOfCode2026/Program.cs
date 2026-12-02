public static class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Advent of Code 2025");
        Console.WriteLine("-------------------");
    DaySelect:
        Console.WriteLine("Select day to run :");
        switch (Console.ReadLine())
        {
            case "1":
                AdventOfCode2026.Day1.Run();
                break;
            case "2":
                AdventOfCode2026.Day2.Run();
                break;
            default:
                Console.WriteLine("Invalid day selected. Please try again."); break;
        }
        Console.WriteLine("-------------------");
        goto DaySelect; // :)) 292
    }
}