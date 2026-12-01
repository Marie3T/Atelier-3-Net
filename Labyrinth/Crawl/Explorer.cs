using Labyrinth.Tiles;

namespace Labyrinth.Crawl;

public class Explorer(ICrawler crawler, Random? random = null)
{
    private readonly Random _random = random ?? Random.Shared;

    public event EventHandler<CrawlingEventArgs>? PositionChanged;
    public event EventHandler<CrawlingEventArgs>? DirectionChanged;
    
    public void GetOut(int n)
    {
        for (int step = 0; step < n; step++)
        {
            if (crawler.FacingTile is Outside)
            {
                break;
            }

            int action = _random.Next(3);
            switch (action)
            {
                case 0:
                    crawler.Direction.TurnLeft();
                    break;
                case 1:
                    crawler.Direction.TurnRight();
                    break;
                case 2:
                    if (crawler.FacingTile.IsTraversable)
                    {
                        crawler.Walk();
                    }
                    break;
            }
        }
    }
}