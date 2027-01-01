using System.Text;

namespace AOC.ConsoleApp.Day05;

internal class Day05Solver(IEnumerable<string> _) : ISolver
{
    private IEnumerable<Instruction> Buttons = new List<Instruction>
    {
        new Backspace(),
        new Append('9'),
        new Base10ToBase8(),
        new Multiply(6),
        new Append('8'),
        new Divide(2),
        new Multiply(7),
        new Replace('1', '9'),
        new Replace('0', '5'),
    };

    public string SolveFirstChallenge()
    {
        var resultsPerNumberOfInstructions = new Dictionary<int, HashSet<string>>
        {
            { 0, new HashSet<string>() { "0" } }
        };
        var numberOfInstructions = 1;
        while (numberOfInstructions <= 3)
        {
            var results = new HashSet<string>();
            var previousResults = resultsPerNumberOfInstructions[numberOfInstructions - 1];
            foreach (var instruction in Buttons)
            {
                foreach(var result in previousResults)
                {
                    results.Add(instruction.ApplyTo(result));
                }
            }
            resultsPerNumberOfInstructions.Add(numberOfInstructions, results);
            numberOfInstructions++;
        }
        var distinctResults = resultsPerNumberOfInstructions.Values.SelectMany(x => x).Distinct();
        return distinctResults.Sum(int.Parse).ToString();
    }

    public string SolveSecondChallenge()
    {
        var allResults = new HashSet<string>() { "0" };
        var newResults = new Queue<string>();
        newResults.Enqueue("0");
        
        while (newResults.Count > 0)
        {
            var newResultsAdded = 0;
            var result = newResults.Dequeue();
            foreach (var instruction in Buttons)
            {
                var newResult = instruction.ApplyTo(result);
                if (newResult.Length < 5 && !allResults.Contains(newResult))
                {
                    allResults.Add(newResult);
                    newResults.Enqueue(newResult);
                    newResultsAdded++;
                }
            }
        }
        return allResults.Sum(int.Parse).ToString();
    }


}

internal interface Instruction
{
    public string ApplyTo(string input);
}

internal class Backspace : Instruction
{
    public string ApplyTo(string input)
    {
        if (input.Length == 1) return "0";
        return input[..^1];
    }
}

internal class Append(char ch) : Instruction
{
    public char ch = ch;

    public string ApplyTo(string input)
    {
        if (input == "0") return ch.ToString();
        return input + ch;
    }
}

internal class Base10ToBase8 : Instruction
{
    public string ApplyTo(string input)
    {
        if (input == "0") return "0";
        var n = int.Parse(input);
        var remainder = n % 8;
        return n >= 8
            ? ApplyTo((n / 8).ToString()) + remainder
            : remainder.ToString();
    }
}

internal class Multiply(int factor) : Instruction
{
    public int factor = factor;

    public string ApplyTo(string input)
    {
        var n = int.Parse(input);
        return (n * factor).ToString();
    }
}

internal class Divide(int divider) : Instruction
{
    public int divider = divider;

    public string ApplyTo(string input)
    {
        var n = int.Parse(input);
        return (n / divider).ToString();
    }
}

internal class Replace(char from, char to) : Instruction
{
    public char from = from;
    public char to = to;

    public string ApplyTo(string input)
    {
        return input.Replace(from, to);
    }
}