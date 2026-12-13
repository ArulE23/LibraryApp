List<int> numInts = [];
List<double> numDoubles = [];
Console.WriteLine("Enter numbers:");
while (true)
{
    string? numInput = Console.ReadLine();
    if (numInput == null || string.Equals(numInput.Trim(), "quit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }
    else if (int.TryParse(numInput, out int numInt))
    {
        numInts.Add(numInt);
    }
    else if (double.TryParse(numInput, out double numDouble))
    {
        numDoubles.Add(numDouble);
    }
    else
    {
        Console.WriteLine("Not a number!");
    }
}
string numIntsStr = string.Join(", ", numInts);
string numDoublesStr = string.Join(", ", numDoubles);
Console.WriteLine($"Integers entered: {numIntsStr}");
Console.WriteLine($"Doubles entered: {numDoublesStr}");