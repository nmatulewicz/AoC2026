using System.Text;

namespace AOC.ConsoleApp.Day04;

internal class Day04Solver(IEnumerable<string> lines) : ISolver
{
    private readonly IEnumerable<string> lines = lines;
    public string SolveFirstChallenge()
    {
        var barcodes = lines;
        var totalRequiredInstructions = 0;
        foreach(var barcode in barcodes)
        {
            totalRequiredInstructions += GetMinimumNumberOfInstructions(barcode);
        }
        return totalRequiredInstructions.ToString();
    }

    public string SolveSecondChallenge()
    {
        var barcodeBuilder = new StringBuilder();
        foreach(var line in lines)
        {
            barcodeBuilder.Append(line);
        }
        var barcode = barcodeBuilder.ToString();
        var requiredInstructions = GetMinimumNumberOfInstructions(barcode);
        return requiredInstructions.ToString();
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
