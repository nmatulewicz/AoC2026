namespace AOC.ConsoleApp.Day03;

internal class Day03Solver : ISolver
{
    private Dictionary<Coordinate, Content> Map { get; init; } 
    private int RowCount {  get; init; }
    private int ColumnCount {  get; init; }

    public const char TREE = '#';
    public const char GROUND = '.';

    public Day03Solver(IEnumerable<string> lines)
    {
        var linesArray = lines.ToArray();
        Map = FillMap(linesArray);
        RowCount = linesArray.Length;
        ColumnCount = linesArray[0].Length;
    }

    public string SolveFirstChallenge()
    {
        var squareCount = 0;
        var treeCoordinates = Map.Where(kvp => kvp.Value == Content.Tree).Select(kvp => kvp.Key)!;

        foreach(var leftTopCorner in treeCoordinates)
        {
            var leftBottomCorners = treeCoordinates.Where(rdc => rdc.Column == leftTopCorner.Column 
                                                               && rdc.Row > leftTopCorner.Row);
            foreach(var leftBottomCorner in leftBottomCorners)
            if (SquareExists(leftTopCorner, leftBottomCorner))
            {
                squareCount++;
            }
        }
        return squareCount.ToString();
    }

    public string SolveSecondChallenge()
    {
        var squareCount = 0;
        var treeCoordinates = Map.Where(kvp => kvp.Value == Content.Tree).Select(kvp => kvp.Key)!;

        foreach (var leftTopCorner in treeCoordinates)
        {
            var leftBottomCorners = treeCoordinates.Where(rdc => rdc.Column <= leftTopCorner.Column
                                                               && rdc.Row > leftTopCorner.Row);
            foreach (var leftBottomCorner in leftBottomCorners)
                if (SquareExists_Part2(leftTopCorner, leftBottomCorner))
                {
                    squareCount++;
                }
        }
        return squareCount.ToString();
    }

    private bool SquareExists(Coordinate leftTopCorner, Coordinate leftBottomCorner)
    {
        var distanceBetweenCorners = leftBottomCorner.Row - leftTopCorner.Row;
        var rightTopCorner = new Coordinate { Column = leftTopCorner.Column + distanceBetweenCorners, Row = leftTopCorner.Row };
        var rightBottomCorner = new Coordinate { Column = rightTopCorner.Column, Row = leftBottomCorner.Row };
        return Map.TryGetValue(rightTopCorner, out Content rtcContent) && rtcContent == Content.Tree
            && Map.TryGetValue(rightBottomCorner, out Content rbcContent) && rbcContent == Content.Tree;
    }
    private bool SquareExists_Part2(Coordinate leftTopCorner, Coordinate leftBottomCorner)
    {
        var rowDeltaBetweenCorners = leftBottomCorner.Row - leftTopCorner.Row;
        var columnDeltaBetweenCorners = leftTopCorner.Column - leftBottomCorner.Column;
        var rightTopCorner = new Coordinate { Column = leftTopCorner.Column + rowDeltaBetweenCorners, Row = leftTopCorner.Row + columnDeltaBetweenCorners };
        var rightBottomCorner = new Coordinate { Column = rightTopCorner.Column - columnDeltaBetweenCorners, Row = rightTopCorner.Row + rowDeltaBetweenCorners };
        return Map.TryGetValue(rightTopCorner, out Content rtcContent) && rtcContent == Content.Tree
            && Map.TryGetValue(rightBottomCorner, out Content rbcContent) && rbcContent == Content.Tree;
    }

    private static Dictionary<Coordinate, Content> FillMap(string[] lines)
    {
        var map = new Dictionary<Coordinate, Content>();

        int row = 0;
        while (row < lines.Length)
        {
            var line = lines[row];
            int col = 0;
            while (col < line.Length)
            {
                var elementChar = line[col];
                var element = elementChar == TREE ? Content.Tree : Content.Ground;
                map.Add(new Coordinate { Column = col, Row = row }, element);
                col++;
            }
            row++;
        }

        return map;
    }
}

public enum Content
{
    Ground, // '.'
    Tree,   // '#'
}

public record Coordinate
{
    public required int Row;
    public required int Column;
}
