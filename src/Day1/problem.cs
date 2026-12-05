namespace Program.Day1;

public class Problem
{
    // Input list
    readonly string input = "data/day1/input.txt";
    // Take top 3
    readonly int n = 3;

    static int GetTopValuesProduct(IEnumerable<string> lines, int n, bool top)
    {
        var groups = lines
            .GroupBy(l => l)
            .Select(l => new
            {
                Id = int.Parse(l.Key),
                Count = l.Count()
            })
            .OrderBy(l => l.Count)
            .Select((id, cnt) => id);

        if (top)
        {
            Console.Error.WriteLine($"Top {top}");
            groups = groups.Reverse().Take(n);
        }
        else
        {
            Console.Error.WriteLine($"Bottom {top}");
            groups = groups.Take(n);
        }
        
        foreach (var group in groups)
        {
            Console.Error.WriteLine(group);
        }

        var res = groups.Aggregate(
            1,
            (total, next) => total * next.Id
        );
        return res;
    }

    public void Part1()
    {
        // Each container contains 1 of 6 items the elves need
        // Input: List of container IDs
        // Task: Identify the three most common IDs in the list and get their product.
        Console.Error.WriteLine("Day 1 - Part 1");
        var lines = File.ReadLines(input);
        var res = GetTopValuesProduct(lines, n, true);
        Console.WriteLine(res);
    }

    public void Part2()
    {
        // Task: Identify the three least common IDs in the list and get their product.
        Console.Error.WriteLine("Day 1 - Part 2");
        var lines = File.ReadLines(input);
        var res = GetTopValuesProduct(lines, n, false);
        Console.WriteLine(res);
    }
}