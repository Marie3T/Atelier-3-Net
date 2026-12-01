using Labyrinth.Crawl;
using Labyrinth.Build;
using Labyrinth.Tiles;

namespace LabyrinthTest.Crawl;

[TestFixture(Description = "Direction unit test class")]
public class AsciiParserTest
{
    private static void AssertThatXY(Direction dir, int x, int y)
    {
        using var all = Assert.EnterMultipleScope();

        Assert.That(dir.DeltaX, Is.EqualTo(x));
        Assert.That(dir.DeltaY, Is.EqualTo(y));
    }

    [Test]
    public void BuildRaisesStartPositionFoundWithExpectedCoordinates()
    {
        var parser = new AsciiParser("""
            +--+
            | x|
            +--+
            """);

        StartEventArgs? receivedArgs = null;
        object? receivedSender = null;
        int callCount = 0;

        parser.StartPositionFound += (sender, args) =>
        {
            callCount++;
            receivedSender = sender;
            receivedArgs = args;
        };

        var tiles = parser.Build(out _);

        using var all = Assert.EnterMultipleScope();
        Assert.That(callCount, Is.EqualTo(1));
        Assert.That(receivedSender, Is.SameAs(parser));
        Assert.That(receivedArgs, Is.Not.Null);
        Assert.That(receivedArgs!.X, Is.EqualTo(2));
        Assert.That(receivedArgs.Y, Is.EqualTo(1));
        Assert.That(tiles[2, 1], Is.TypeOf<Room>());
    }

    [Test]
    public void BuildRaisesStartPositionFoundForEachX()
    {
        var parser = new AsciiParser("""
            +------+
            |x |k x|
            |/--|x-|
            |x     |
            +------+
            """);

        var positions = new List<(int X, int Y)>();

        parser.StartPositionFound += (_, args) =>
        {
            positions.Add((args.X, args.Y));
        };

        parser.Build(out _);

        Assert.That(positions, Is.EqualTo(new[]
        {
            (1, 1),
            (5, 1),
            (5, 2),
            (1, 3)
        }));
    }

}
