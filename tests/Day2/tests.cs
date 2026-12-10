namespace tests.Day2;

public class GetTraveledDstTests
{
    readonly string waypoint_pattern = "roygbv";
    readonly string waypoints = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void CorrectDstDefined(string program, int exp_dst)
    {
        var res = Program.Day2.Problem.GetTraveledDstDefined(waypoints, program);
        Assert.Equal(res, exp_dst);
    }

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void CorrectDst(string program, int exp_dst)
    {
        var res = Program.Day2.Problem.GetTraveledDst(waypoint_pattern, program);
        Assert.Equal(res, exp_dst);
    }

    [Theory]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void CorrectDstMax(string program, int exp_dst)
    {
        var res = Program.Day2.Problem.GetTraveledDstMax(waypoint_pattern, program);
        Assert.Equal(res, exp_dst);
    }
}