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
    [InlineData("r???g", "rgr")]
    [InlineData("y????g?", "yg")]
    [InlineData("yr????y?", "yr")]
    [InlineData("??gb??", "gb")]
    [InlineData("???vo?", "ov")]
    [InlineData("????r?o?", "orr")]
    public void MinNumInstruction(string src, string exp)
    {
        string min_instr = Program.Day4.Problem.FindMinInstruction(src);
        Assert.Equal(exp, min_instr);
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
