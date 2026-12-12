namespace tests.Day1;

public class GetTopValuesProductTests
{
    readonly List<string> lines = [
        "57",
        "57",
        "55",
        "57",
        "76",
        "78",
        "57",
        "45",
        "43",
        "78",
        "43",
        "76",
        "43",
        "78",
        "57",
        "45",
        "57",
        "76",
        "43",
        "43",
        "76",
    ];
    readonly int expected_top = 186276;
    readonly int expected_bottom = 193050;

    [Fact]
    public void CorrectTopValuesProduct()
    {
        var res = Program.Day1.Problem.GetTopValuesProduct(lines, 3, true);
        Assert.Equal(expected_top, res);
    }

    [Fact]
    public void CorrectBottomValuesProduct()
    {
        var res = Program.Day1.Problem.GetTopValuesProduct(lines, 3, false);
        Assert.Equal(expected_bottom, res);
    }
}
