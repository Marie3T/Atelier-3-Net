using Labyrinth.Build;
using Labyrinth.Crawl;

const string map = """
    +--+--------+
    |  /        |
    |  +--+--+  |
    |     |k    |
    +--+  |  +--+
       |k  x    |
    +  +-------/|
    |           |
    +-----------+
    """;

var labyrinth = new Labyrinth.Labyrinth(new AsciiParser(map));
var crawler = labyrinth.NewCrawler();
var explorer = new Explorer(crawler);

Console.Clear();
Console.WriteLine(labyrinth);

int lastX = crawler.X;
int lastY = crawler.Y;

char GetArrow(Direction dir)
{
    if (dir == Direction.North) return '^';
    if (dir == Direction.East) return '>';
    if (dir == Direction.South) return 'v';
    return '<';
}

void RedrawExplorer(object? _, CrawlingEventArgs e)
{
    Console.SetCursorPosition(lastX, lastY);
    Console.Write(' ');

    lastX = e.X;
    lastY = e.Y;

    Console.SetCursorPosition(e.X, e.Y);
    Console.Write(GetArrow(e.Direction));
}

Console.SetCursorPosition(lastX, lastY);
Console.Write(GetArrow(crawler.Direction));

explorer.PositionChanged += RedrawExplorer;
explorer.DirectionChanged += RedrawExplorer;

explorer.GetOut(50);
