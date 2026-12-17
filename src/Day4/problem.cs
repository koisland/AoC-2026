
namespace Program.Day4;

public class Problem
{
    readonly string input = "data/Day4/input.txt";

    public static string FindMinInstruction(string line)
    {
        int l = line.Length;
        HashSet<char> all_chars = [..
            line
            .Select(e => e)
            .Where(e => e != '?')
        ];

        // Short-circuit if 0 or 1 length.
        if (all_chars.Count == 0)
        {
            return "r";
        }
        else if (all_chars.Count == 1)
        {
            return string.Join(string.Empty, all_chars);
        }
        ;

        string min_instr = "";
        for (int i = 1; i < l + 1; i += 1)
        {
            // Find all non-overlapping intervals
            int j = i;
            List<string> all_substrs = [line[0..i]];
            int substr_len = i;
            while (j < l)
            {
                string next_substr = line[j..Math.Min(j + i, l)];
                int l_diff = substr_len - next_substr.Length;
                // Need to be same length.
                if (l_diff > 0)
                {
                    string diff = new('?', l_diff);
                    next_substr += diff;
                }
                all_substrs.Add(next_substr);
                j += i;
            }

            // Check if each character equals
            bool is_equal = true;
            // Clear min_instr to build on
            min_instr = "";
            // Go through all positions across all windows
            for (int k = 0; k < substr_len; k += 1)
            {
                // Have to be all the same
                // One character w/o ?
                var chars = all_substrs.Select(s => s[k])
                    .Where(c => c != '?')
                    .Distinct()
                    .ToArray();

                // Ambiguity where more than one character. Skip
                // Otherwise, is wildcard charcter or single unambiguous character.
                if (chars.Length > 1)
                {
                    is_equal = false;
                    break;
                }
                else
                {
                    var new_char = chars.Length == 0 ? 'r' : chars[0];
                    min_instr += new_char;
                }
            }

            // Check if all characters present
            bool has_all_chars = all_chars
                .Intersect(
                    all_substrs.SelectMany(s => s).Order().Distinct()
                ).Count() == all_chars.Count;

            // Equal and all characters are accounted for. Greedy break early.
            if (is_equal && has_all_chars)
            {
                // Console.Error.WriteLine($"{line}: {min_instr}");
                break;
            }
        }
        return min_instr;
    }

    public static int FindMinInstructions(string[] lines)
    {
        int num_instr = 0;
        foreach (string line in lines)
        {
            // Console.Error.WriteLine(line);
            string min_instr = FindMinInstruction(line);
            num_instr += min_instr.Length;
        }
        return num_instr;
    }

    public void Part1()
    {
        Console.Error.WriteLine("Day 4 - Part 1");
        string[] src = File.ReadAllLines(input);
        int num_instr = FindMinInstructions(src);
        Console.WriteLine(num_instr);
    }

    public void Part2()
    {
        Console.Error.WriteLine("Day 4 - Part 2");
        string src = File.ReadAllText(input);
        src = src.Replace("\n", string.Empty);
        int num_instr = FindMinInstructions([src]);
        Console.WriteLine(num_instr);
    }
}
