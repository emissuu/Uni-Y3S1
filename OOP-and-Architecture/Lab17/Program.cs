namespace Lab17;

public class Program
{
    public static void Main()
    {
        // Expected: 2025
        var input = "6 | 7a | -9 | 2 | 4 | 9 | -2 | 9 | 15 | 15 | f | 7 | 1o | -9";

        var result = input
            .Split('|')
            .Where(x => int.TryParse(x, out int _))
            .Select(x => int.Parse(x))
            .OrderByDescending(x => x)
            .Take(3)
            .Aggregate(1, (x, y) => x * y);
        
        Console.WriteLine(result);
    }
}