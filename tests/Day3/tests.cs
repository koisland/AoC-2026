namespace tests.Day3;

public class Day3Tests
{
    [Theory]
    [InlineData(
        """
        #..#
        .##.
        .##.
        #..#
        """,
    2)]
    [InlineData(
        """
        #...#
        .....
        ..#.#
        .....
        #.#.#
        """,
    2)]
    [InlineData(
        """
        #...#..
        .......
        ..#...#
        .......
        #...#..
        .......
        ..#...#
        """,
    2)]
    [InlineData(
        """
        .##..
        .##.#
        .....
        #.##.
        ..##.
        """,
    2)]
    [InlineData(
        """
        #.#.#
        .....
        #.#.#
        .....
        #.#.#
        """,
    5)]
    [InlineData(
        """
        #####
        #####
        #####
        #####
        #####
        """,
    30)]
    public void CorrectNumSquares(string grid, int exp)
    {
        int num_squares = Program.Day3.Problem.GetNumSquares(grid);
        Assert.Equal(num_squares, exp);
    }

    [Theory]
    [InlineData(
        """
        #...#
        .....
        .....
        .....
        #...#
        """,
    1)]
    [InlineData(
        """
        ..#..
        .....
        #...#
        .....
        ..#..
        """,
    1)]
    [InlineData(
        """
        ..#....
        ....#..
        .#....#
        ...#...
        #....#.
        ..#....
        ....#..
        """,
    6)]
    [InlineData(
        """
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """,
    5)]
    [InlineData(
        """
        #######
        #######
        #######
        #######
        #######
        #######
        #######
        """,
    196)]
    public void CorrectNumSquaresRot(string grid, int exp)
    {
        int num_squares = Program.Day3.Problem.GetNumSquaresRot(grid);
        Assert.Equal(num_squares, exp);
    }

    [Theory]
    [InlineData(
        "",
        "src is empty."
    )]
    [InlineData(
        """
        #..#
        .##.
        .##.
        #..#
        """,
        null
    )]
    [InlineData(
        """
        #..#
        .##.
        .##.
        #..
        """,
        "src dimensions (4, 4) do not equal expected length of grid (15)."
    )]
    public void ConstructGrid(string src, string? exp_exc_msg)
    {
        try
        {
            _ = new Program.Day3.Grid(src);
        }
        catch (Exception exc_typ)
        {
            Assert.Equal(exc_typ.Message, exp_exc_msg);
        }
    }

    [Theory]
    [InlineData(0, 0, '#')]
    [InlineData(1, 0, '.')]
    [InlineData(5, 5, null)]
    public void FindGrid(int x, int y, char? exp)
    {
        var grid = new Program.Day3.Grid(
            """
            #..#
            .##.
            .##.
            #..#
            """
        );
        var elem = grid.Find(x, y);
        Assert.Equal(elem, exp);
    }
}
