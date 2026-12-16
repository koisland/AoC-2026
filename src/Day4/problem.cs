
namespace Program.Day4;

public class Problem
{
    readonly string input = "data/Day4/input.txt";

    public static string FindMinInstruction(string line)
    {
        int l = line.Length;
        // Console.Error.WriteLine($"{line}");
        HashSet<char> all_chars = [.. line
            .Select(e => e)
            .Where(e => e != '?')];

        // Short-circuit if 0 or 1 length.
        if (all_chars.Count == 0)
        {
            return "r";
        }
        else if (all_chars.Count == 1)
        {
            return string.Join(string.Empty, all_chars);
        }

        string min_instr = "";
        for (int i = 1; i < l + 1; i += 1)
        {
            string substr = line[0..i];
            string next_substr = line[i..Math.Min(i + i, l)];

            int l_diff = substr.Length - next_substr.Length;
            // Need to be same length.
            if (l_diff > 0)
            {
                string diff = new('?', l_diff);
                next_substr += diff;
            }

            // Check if each character equals
            bool is_equal = true;
            // Clear min_instr to build on
            min_instr = "";
            foreach ((char c1, char c2) in substr.Zip(next_substr))
            {
                bool c1_qst = c1 == '?';
                bool c2_qst = c2 == '?';
                bool c_is_equal = c1 == c2 || c1_qst || c2_qst;
                if (!c_is_equal)
                {
                    is_equal = false;
                    break;
                }
                if (c1_qst & c2_qst)
                {
                    // TODO: This needs to use an existing character to avoid increasing costs.
                    min_instr += all_chars.First();
                }
                else if (c1_qst)
                {
                    min_instr += c2;
                }
                else
                {
                    min_instr += c1;
                }
            }

            // Check if all characters present
            bool has_all_chars = all_chars
                .Intersect(
                    substr.Union(next_substr).Order().Distinct()
                ).Count() == all_chars.Count;

            // Equal and all characters are accounted for. Greedy break early.
            if (is_equal && has_all_chars)
            {
                // Console.Error.WriteLine($"{substr},{next_substr},{is_equal & has_all_chars}, {min_instr}");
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
}
