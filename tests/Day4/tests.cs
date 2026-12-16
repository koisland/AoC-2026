namespace tests.Day4;

public class Day4Tests
{
    [Theory]
    [InlineData("o??v???y", "oryvr")]
    [InlineData("??bg?v??", "rvbg")]
    [InlineData("?rv", "vr")]
    [InlineData("??b?????", "b")]
    [InlineData("???", "r")]
    [InlineData("rgbrgbrgbr", "rgb")]
    public void MinNumInstruction(string src, string exp)
    {
        string min_instr = Program.Day4.Problem.FindMinInstruction(src);
        // Console.Error.WriteLine(min_instr);
        Assert.Equal(min_instr, exp);
    }

    [Fact]
    public void MinNumInstructions()
    {
        int num_inst = Program.Day4.Problem.FindMinInstructions([
            "o??v???y",
            "??bg?v??",
            "?rv",
            "??b?????",
            "???",
            "rgbrgbrgbr"
        ]);
        Assert.Equal(16, num_inst);
    }
}
