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
        // TODO 
    };

    public string SolveFirstChallenge()
    {
        return "wow";
    }

    public string SolveSecondChallenge()
    {
        return "3";
    }


}

internal interface Instruction
{
    public string Apply(string input);
}

internal class Backspace : Instruction
{
    public string Apply(string input)
    {
        if (input.Length == 1) return "0";
        return input[..^1];
    }
}

internal class Append(char ch) : Instruction
{
    public char ch = ch;

    public string Apply(string input)
    {
        if (input == "0") return ch.ToString();
        return input + ch;
    }
}

internal class Base10ToBase8 : Instruction
{
    public string Apply(string input)
    {
        if (input == "0") return "0";
        var n = int.Parse(input);
        var remainder = n % 8;
        return n >= 8
            ? Apply((n / 8).ToString()) + remainder
            : remainder.ToString();
    }
}

internal class Multiply(int factor) : Instruction
{
    public int factor = factor;

    public string Apply(string input)
    {
        var n = int.Parse(input);
        return (n * factor).ToString();
    }
}