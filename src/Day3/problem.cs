namespace Program.Day3;


public readonly struct Grid
{
    public readonly int Dim;
    public string Src { get; }

    public Grid(string src)
    {
        string[] split_src = src.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        int dim = split_src.Length;
        if (dim == 0)
        {
            throw new InvalidDataException("src is empty.");
        }
        var clean_src = src.Replace(Environment.NewLine, string.Empty);
        if (dim * dim != clean_src.Length)
        {
            throw new InvalidDataException($"src dimensions ({dim}, {dim}) do not equal expected length of grid ({clean_src.Length}).");
        }
        Src = clean_src;
        Dim = dim;
    }

    public readonly char? Find(int x, int y)
    {
        try
        {
            return Src[x * Dim + y];
        }
        catch (IndexOutOfRangeException)
        {
            return null;

        }
    }

    public readonly string Draw(IEnumerable<(int, int, char)> points)
    {
        List<char> grid = [.. Src];
        foreach ((int x, int y, char c) in points)
        {
            grid[x * Dim + y] = c;
        }
        // In reverse to maintain position
        for (int i = Src.Length; i >= 0; i = checked(i - Dim))
        {
            grid.Insert(i, '\n');
        }
        return new string([.. grid]);
    }
}

public class Problem
{

    readonly string input = "data/day3/input.txt";

    public static int GetNumSquares(string src)
    {
        int num_squares = 0;
        var grid = new Grid(src);

        var iter_grid = grid.Src.Select((e, idx) => (e, idx));

        foreach ((char val, int idx) in iter_grid)
        {
            // Has top left
            if (val != '#')
            {
                continue;
            }
            int x = idx / grid.Dim;
            int y = idx % grid.Dim;

            // Find # to the right side
            int new_x = x + 1;

            while (grid.Find(new_x, y) is not null)
            {
                var next_val = grid.Find(new_x, y);
                // Not has top right
                if (next_val != '#')
                {
                    // Keep going right
                    new_x += 1;
                    continue;
                }
                int offset = new_x - x;
                int x_offset = x + offset;
                int y_offset = y + offset;
                // Hit bounds of grid.
                if (x_offset >= grid.Dim || y_offset >= grid.Dim)
                {
                    break;
                }
                // Has bottom left
                bool has_bottom = grid.Find(x, y_offset) == '#';
                // Has bottom right
                bool has_diag = grid.Find(x_offset, y_offset) == '#';

                if (has_bottom && has_diag)
                {
                    // var grid_highlight = grid.Draw(
                    //     [
                    //         (x, y, '*'),
                    //         (new_x, y, '+'),
                    //         (x, y_offset, '-'),
                    //         (x_offset, y_offset, 'x')
                    //     ]
                    // );
                    // Console.WriteLine($"({x},{y})\n{grid_highlight}");
                    num_squares += 1;
                }
                // Keep going right
                new_x += 1;
            }
        }

        return num_squares;
    }

    public void Part1()
    {
        Console.Error.WriteLine("Day 3 - Part 1");
        string src = File.ReadAllText(input).Trim();
        int num_squares = GetNumSquares(src);
        Console.WriteLine(num_squares);
    }
}
