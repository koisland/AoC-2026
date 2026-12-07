namespace Program.Day2;

public class Problem
{
    readonly string input = "data/day2/input.txt";

    public static int GetTraveledDst(string wp_ptn, string prog)
    {
        // No program
        if (string.IsNullOrEmpty(prog))
        {
            return 0;
        }
        int dst = 0;
        
        // r, 0
        // o, 1
        // y, 2
        // g, 3
        // b, 4
        // v, 5
        int wp_ptn_len = wp_ptn.Length;
        // Assumes no duplicates
        Dictionary<char, int> wp_idxs = wp_ptn
            .Select((elem, idx) => (elem, idx))
            .ToDictionary();
        
        int prev_wp_idx = 0;
        foreach (char wp in prog)
        {
            // Current index
            // Console.WriteLine($"({wp})");
            int wp_idx = wp_idxs[wp];
            // Distance from previous wp
            int offset = wp_idx - prev_wp_idx;
            // Do we overflow and go into next wp pattern?
            // Then, add length of pattern.
            if (wp_idx <= prev_wp_idx)
            {
                offset += wp_ptn_len;
            }
            dst += offset;
            // Console.WriteLine($"{wp}, {wp_idx}, {prev_wp_idx}, {offset}");
            prev_wp_idx = wp_idx;
        }

        return dst;
    }

    // Didn't read the prompt dummy. Leaving because good to know.
    public static int GetTraveledDstDefined(string wps, string prog)
    {
        // No program
        if (string.IsNullOrEmpty(prog))
        {
            return 0;
        }
        // Total distance traveled
        int dst = 0;
        int dst_from_last_wp = 1;

        // Index to the current position in program
        int idx_prog = 0;

        // Skip initial position
        foreach (char wp in wps[1..])
        {
            char? des_wp = null;
            // Finished waypoints in prog
            try
            {
                des_wp = prog[idx_prog];
            } catch (IndexOutOfRangeException)
            {
                break;
            }
            // If matches current wp in program
            if (wp == des_wp)
            {
                // Add distance
                dst += dst_from_last_wp;
                // Increment index of program
                idx_prog += 1;
                // Reset dst from last wp
                dst_from_last_wp = 1;
                continue;
            }
            dst_from_last_wp += 1;
        }
        return dst;
    }

    public void Part1()
    {
        Console.Error.WriteLine("Day 2 - Part 1");
        var line = File.ReadAllText(input).Replace("\n", string.Empty);
        var dst = GetTraveledDst("roygbv", line);
        Console.WriteLine(dst);
    }
}