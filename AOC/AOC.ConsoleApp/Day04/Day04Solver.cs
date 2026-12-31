namespace AOC.ConsoleApp.Day04;

internal class Day04Solver(IEnumerable<string> lines) : ISolver
{
    private readonly IEnumerable<string> barcodes = lines;
    public string SolveFirstChallenge()
    {
        var totalRequiredInstructions = 0;
        foreach(var barcode in barcodes)
        {
            totalRequiredInstructions += GetMinimumNumberOfInstructions(barcode);
        }
        return totalRequiredInstructions.ToString();
    }

    public string SolveSecondChallenge()
    {
        return "TODO";
    }

    private int GetMinimumNumberOfInstructions(string barcode)
    {
        int numberOfInstructions = 1;
        while (true)
        {
            if (CanBarcodeBeWrittenWithNInstructions(barcode, numberOfInstructions))
            {
                return numberOfInstructions;
            }
            numberOfInstructions++;
        }
    }

    private bool CanBarcodeBeWrittenWithNInstructions(string barcode, int numberOfInstructions)
    {
        var colorPerModuloRestitute = new Dictionary<int, char>();
        var index = 0;
        while (index < barcode.Length)
        {
            var current = barcode[index];
            if (current != '?')
            {
                var modulyRestitute = index % numberOfInstructions;
                var alreadyAssigned = colorPerModuloRestitute.TryGetValue(modulyRestitute, out var color);
                if (!alreadyAssigned) { colorPerModuloRestitute[modulyRestitute] = current; }
                else if (color != current) return false;
            }
            index++;
        }
        return true;
    }
}
