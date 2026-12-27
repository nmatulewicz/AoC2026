namespace AOC.ConsoleApp.Day01;

internal class Day01Solver(IEnumerable<string> lines) : ISolver
{
    private readonly IEnumerable<string> _lines = lines;

    private const int NUMBER_OF_IDS_TO_MULTIPLY = 3;

    public string SolveFirstChallenge()
    {
        var ids = _lines.Select(line => int.Parse(line));
        var countPerId = ids.Distinct().ToDictionary(id => id, _ => 0);
        foreach (var id in ids)
        {
            countPerId[id]++;
        }
        var restult = 1;
        var multiplyCount = 0;
        while (multiplyCount < NUMBER_OF_IDS_TO_MULTIPLY)
        {
            var kvpWithGreatestCount = countPerId.MaxBy(kvp => kvp.Value);
            Console.WriteLine($"Id: {kvpWithGreatestCount.Key}, Count: {kvpWithGreatestCount.Value}");
            countPerId.Remove(kvpWithGreatestCount.Key);
            restult *= kvpWithGreatestCount.Key;
            multiplyCount++;
        }
        
        return restult.ToString();

        // 186169411 --> TOO HIGH
    }

    public string SolveSecondChallenge()
    {
        var ids = _lines.Select(line => int.Parse(line));
        var countPerId = ids.Distinct().ToDictionary(id => id, _ => 0);
        foreach (var id in ids)
        {
            countPerId[id]++;
        }
        var restult = 1;
        var multiplyCount = 0;
        while (multiplyCount < NUMBER_OF_IDS_TO_MULTIPLY)
        {
            var kvpWithSmallestCount = countPerId.MinBy(kvp => kvp.Value);
            Console.WriteLine($"Id: {kvpWithSmallestCount.Key}, Count: {kvpWithSmallestCount.Value}");
            countPerId.Remove(kvpWithSmallestCount.Key);
            restult *= kvpWithSmallestCount.Key;
            multiplyCount++;
        }

        return restult.ToString();
    }
}
