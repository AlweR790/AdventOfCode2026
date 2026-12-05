using System.Text.RegularExpressions;

namespace AdventOfCode2026.Days
{
    public class Day5 : Day
    {
        public override object? Part1()
        {
            var instructions = Input.Replace("[", "").Replace("]", "").Split(" ").Append("").ToList();
            Regex numRegex = new Regex(@"^[0-9]$");
            var canChangeZero = instructions.Where(x => numRegex.IsMatch(x) || x.Contains("0->")).ToArray();

            List<int> possibleNums = new List<int>();
            foreach (var firstInstruction in canChangeZero)
            {
                foreach (var secondInstruction in instructions)
                {
                    foreach (var thirdInstruction in instructions)
                    {
                        var currentValue = 0;
                        currentValue = ApplyInstruction(currentValue, firstInstruction);
                        currentValue = ApplyInstruction(currentValue, secondInstruction);
                        currentValue = ApplyInstruction(currentValue, thirdInstruction);
                        if (!possibleNums.Contains(currentValue))
                        {
                            possibleNums.Add(currentValue);
                        }
                    }
                }
            }
            return possibleNums.Sum();
        }
        public override object? Part2()
        {
            var instructions = Input.Replace("[", "").Replace("]", "").Split(" ").ToList();
            Regex numRegex = new Regex(@"^[0-9]$");
            var canChangeZero = instructions.Where(x => numRegex.IsMatch(x) || x.Contains("0->")).ToArray();

            List<int> possibleNums = new List<int>();
            foreach (var startInstruction in canChangeZero)
            {
                int result = 0;
                result = ApplyInstruction(result, startInstruction);
                if (!possibleNums.Contains(result))
                {
                    possibleNums.Add(result);
                }
                StartRecursion(result, ref possibleNums, instructions);
            }
            return possibleNums.Sum();

        }

        public static void StartRecursion(int number, ref List<int> possibleNumbers, List<string> instructions)
        {
            Stack<string> remainingInstructions = new Stack<string>(instructions);
            while (remainingInstructions.Count > 0)
            {
                var currentInstruction = remainingInstructions.Pop();
                var nextNumber = ApplyInstruction(number, currentInstruction);
                if (nextNumber < 10000 && nextNumber > 0)
                {
                    if (!possibleNumbers.Contains(nextNumber))
                    {
                        possibleNumbers.Add(nextNumber);
                        StartRecursion(nextNumber, ref possibleNumbers, instructions);
                    }
                }
            }
        }

        public static int ApplyInstruction(int currentValue, string instruction)
        {
            if (instruction.Contains("->"))
            {
                var parts = instruction.Split("->");
                currentValue = int.Parse(currentValue.ToString().Replace(parts[0], parts[1]));
                return currentValue;
            }
            if (instruction.Contains('*'))
            {
                var parts = instruction.Split("*");
                currentValue *= int.Parse(parts[1]);
                return currentValue;
            }
            if (instruction.Contains('/'))
            {
                var parts = instruction.Split("/");
                currentValue /= int.Parse(parts[1]);
                return currentValue;
            }
            if (instruction.Contains("bksp"))
            {
                currentValue /= 10;
                return currentValue;
            }
            if (instruction.Contains("oct"))
            {
                return int.Parse(Convert.ToString(currentValue, 8));
            }
            return int.Parse(currentValue + instruction);
        }
    }
}