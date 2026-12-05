namespace Program.Day1;

public class Problem
{
    // Input list
    readonly string input = "data/day1/input.txt";
    // Take top 3
    readonly int n = 3;

    static int GetTopValues(IEnumerable<string> lines, int n, bool top)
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
            Console.Error.WriteLine("Top 3");
            groups = groups.Reverse().Take(n);
        }
        else
        {
            Console.Error.WriteLine("Bottom 3");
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
        // Task: Identify the three most common IDs in the list
        Console.Error.WriteLine("Day 1 - Part 1");
        var lines = File.ReadLines(input);
        var res = GetTopValues(lines, n, true);
        Console.WriteLine(res);
    }

    public void Part2()
    {
        Console.Error.WriteLine("Day 1 - Part 2");
        var lines = File.ReadLines(input);
        var res = GetTopValues(lines, n, false);
        Console.WriteLine(res);
    }
}