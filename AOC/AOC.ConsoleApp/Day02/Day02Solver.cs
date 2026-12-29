namespace AOC.ConsoleApp.Day02;

internal class Day02Solver(IEnumerable<string> lines) : ISolver
{
    private readonly IEnumerable<Color> _program = lines.Single().Select(ToColor);

    public string SolveFirstChallenge()
    {
        var startPosition = new Position { Color = Color.Red, DistanceFromStart = 0 };
        var currentPosition = startPosition;
        foreach (var color in _program)
        {
            currentPosition = currentPosition.GetNextPosition(color);
        }
        return currentPosition.DistanceFromStart.ToString();
    }

    public string SolveSecondChallenge()
    {
        return "TODO";
    }

    private static Color ToColor(char ch)
    {
        return ch switch
        {
            'r' => Color.Red,
            'o' => Color.Orange,
            'y' => Color.Yellow,
            'g' => Color.Green,
            'b' => Color.Blue,
            'v' => Color.Violet,
            _ => throw new NotImplementedException()
        };
    }
}

internal enum Color
{
    Red = 1,
    Orange = 2,
    Yellow = 3,
    Green = 4,
    Blue = 5,
    Violet = 6,
}

internal record Position 
{
    public required Color Color;
    public required int DistanceFromStart;

    public Position GetNextPosition(Color color)
    {
        return new Position
        {
            Color = color,
            DistanceFromStart = DistanceFromStart + GetDistanceToNext(color),
        };
    }

    public int GetDistanceToNext(Color color)
    {
        if (color > this.Color)
        {
            return color - this.Color;
        }
        else
        {
            return color - this.Color + (int)Enum.GetValues<Color>().Max();
        }
    }
}
