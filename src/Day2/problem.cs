namespace Program.Day2;

public class Problem
{
    readonly string input = "data/day2/input.txt";

    public static int GetTraveledDstMax(string wp_ptn, string prog)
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
        
        // Remain wps to decrement
        Dictionary<char, int> wp_prog = prog
            .GroupBy(elem => elem)
            .ToDictionary(elem => elem.Key, elem => elem.Count());

        int prev_wp_idx = 0;

        while (true)
        {
            // Query wp in program that are non-zero
            var qry_nonempty_wp = wp_prog.Where(wp => wp.Value > 0).Select(wp => wp.Key);
            if (!qry_nonempty_wp.Any())
            {
                break;
            }

            // Store max waypoint distance
            char? max_wp = null;
            int max_wp_dst = 0;

            // Then for each available wp in program left, calculate distance from current position
            // TODO: You could cache the results based on which prev_wp_idx we are at.
            foreach (char wp_avail in qry_nonempty_wp)
            {
                // Current index
                // Console.WriteLine($"({wp})");
                int wp_idx = wp_idxs[wp_avail];
                // Distance from previous wp
                int offset = wp_idx - prev_wp_idx;
                // Do we overflow and go into next wp pattern?
                // Then, add length of pattern.
                if (wp_idx <= prev_wp_idx)
                {
                    offset += wp_ptn_len;
                }

                // Set if greatest distance
                if (max_wp_dst <= offset)
                {
                    max_wp = wp_avail;
                    max_wp_dst = offset;
                }
            }

            // choose max
            if (max_wp is null)
            {
                throw new InvalidDataException("Invalid state. Should not have null max_wp");
            }
            char resolved_max_wp = max_wp ?? '?';
            int max_wp_idx = wp_idxs[resolved_max_wp];
            
            dst += max_wp_dst;
            prev_wp_idx = max_wp_idx;
            // Console.WriteLine($"{resolved_max_wp} - {max_wp_dst}");

            // Decrement used wp
            wp_prog[resolved_max_wp] -= 1; 

        }

        return dst;
    }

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

    public void Part2()
    {
        Console.Error.WriteLine("Day 2 - Part 2");
        var line = File.ReadAllText(input).Replace("\n", string.Empty);
        var dst = GetTraveledDstMax("roygbv", line);
        Console.WriteLine(dst);
    }
}