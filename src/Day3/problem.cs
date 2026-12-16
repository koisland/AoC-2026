namespace Program.Day3;

public struct Position
{
    public int X { get; set; }
    public int Y { get; set; }
    public char Val { get; set; }
    public int Idx { get; set; }

    // https://stackoverflow.com/a/34374437
    public readonly Position Rotate(float ox, float oy, double angle)
    {
        float dX = X - ox;
        float dY = Y - oy;
        double sin_angle = Math.Sin(angle);
        double cos_angle = Math.Cos(angle);
        double qx = ox + (cos_angle * dX) - (sin_angle * dY);
        double qy = oy + (sin_angle * dX) + (cos_angle * dY);

        return new Position
        {
            // C# casting just takes integer part so we need to round first.
            X = (int)Math.Round(qx),
            Y = (int)Math.Round(qy),
            Val = Val,
            Idx = Idx
        };
    }
}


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

    public readonly IEnumerable<Position> Iter()
    {
        var iter_grid = Src.Select((e, idx) => (e, idx));
        foreach ((char val, int idx) in iter_grid)
        {
            int x = idx / Dim;
            int y = idx % Dim;
            yield return new Position { X = x, Y = y, Val = val, Idx = idx};
        }
    }

    public readonly string Draw(IEnumerable<(int, int, char)> points)
    {
        List<char> grid = [.. Src];
        foreach ((int x, int y, char c) in points)
        {
            try
            {
                grid[x * Dim + y] = c;
            } catch (ArgumentOutOfRangeException)
            {
                continue;
            }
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

    readonly string input = "data/Day3/input.txt";

    public static int GetNumSquaresRot(string src)
    {
        int num_squares = 0;
        var grid = new Grid(src);

        // Get all positions
        // Sort by x and provide index
        // This allows up to only select other positions with a greater x
        List<(Position, int)> sorted_positions = grid.Iter()
            .Where(e => e.Val == '#')
            .OrderBy(e => e.X)
            .Select((e, idx) => (e, idx))
            .ToList();

        foreach ((Position pos_1, int idx) in sorted_positions)
        {
            // Filter positions again where X and Y are greater.
            // TODO: This could be better where can binary search the Y condition.
            var gt_x_positions = sorted_positions[idx..].Where(e => e.Item1.Y > pos_1.Y);
            foreach ((Position pos_2, _) in gt_x_positions)
            {

                // Rotate point 2 about point 1. CCW so add PI since grid is top-> down
                var pos_rot = pos_2.Rotate(pos_1.X, pos_1.Y, Math.PI + (Math.PI  / 2));
                // Skip if OOB
                if (
                    pos_rot.X < 0 || pos_rot.X > grid.Dim ||
                    pos_rot.Y < 0 || pos_rot.Y > grid.Dim
                )
                {
                    continue;
                }

                // Sum up dX and dY to get opposing corner
                int dX = (pos_2.X - pos_1.X) + (pos_rot.X - pos_1.X);
                int dY = (pos_2.Y - pos_1.Y) + (pos_rot.Y - pos_1.Y);
                var x_diag = pos_1.X + dX;
                var y_diag = pos_1.Y + dY;
                bool found_corner = grid.Find(pos_rot.X, pos_rot.Y) == '#';
                bool found_diag = grid.Find(x_diag, y_diag) == '#';
                if (found_diag && found_corner)
                {
                    // var grid_str = grid.Draw([
                    //     (pos_1.X, pos_1.Y, 'o'),
                    //     (pos_2.X, pos_2.Y, 'o'),
                    //     (pos_rot.X, pos_rot.Y, 'o'),
                    //     (x_diag, y_diag, 'o'),
                    // ]);
                    // Console.WriteLine($"{grid_str}");
                    // Console.WriteLine($"X={pos_1.X}; Y={pos_1.Y}");
                    // Console.WriteLine($"X2={pos_2.X}; Y2={pos_2.Y}");
                    // Console.WriteLine($"rX={pos_rot.X}; rY={pos_rot.Y}");
                    // Console.WriteLine($"dX={x_diag}; dY={y_diag};");                    
                    num_squares += 1;
                }
            }
        }
        return num_squares;
    }

    public static int GetNumSquares(string src)
    {
        int num_squares = 0;
        var grid = new Grid(src);

        foreach (Position pos in grid.Iter())
        {
            // Has top left
            if (pos.Val != '#')
            {
                continue;
            }
            (int x, int y, char val, int idx) = (
                pos.X, pos.Y, pos.Val, pos.Idx
            );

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

    public void Part2()
    {
        Console.Error.WriteLine("Day 3 - Part 2");
        string src = File.ReadAllText(input).Trim();
        int num_squares = GetNumSquaresRot(src);
        Console.WriteLine(num_squares);
    }
}
