namespace AdventOfCode2026.Days
{
    public class Day4 : Day
    {
        public override object? Part1()
        {
            var totalCost = 0;
            foreach (var line in Lines)
            {
                totalCost += CostOfLine(line);
            }
            return totalCost;
        }

        override public object? Part2()
        {
            var barcode = Input;
            barcode = barcode.Replace("\r\n", "");
            return CostOfLine(barcode);
        }

        private static int CostOfLine(string line)
        {
            for (var period = 1; period <= line.Length; period++)
            {
                var instructions = new char?[period];
                var valid = true;

                for (var position = 0; position < line.Length; position++)
                {
                    var color = line[position];
                    if (color == '?')
                    {
                        continue;
                    }

                    var instructionIndex = position % period;
                    if (instructions[instructionIndex] is char existingColor && existingColor != color)
                    {
                        valid = false;
                        break;
                    }

                    instructions[instructionIndex] = color;
                }

                if (valid)
                {
                    return period;
                }
            }
            return 0;
        }
    }
}
