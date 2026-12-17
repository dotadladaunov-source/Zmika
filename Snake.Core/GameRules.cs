namespace Snake.Core;

public enum Difficulty { Classic, Hard }

public abstract class GameRules
{
    public abstract Difficulty Difficulty { get; }
    public abstract IEnumerable<Cell> CreateObstacles(int width, int height);
}
public sealed class ClassicRules : GameRules
{
    public override Difficulty Difficulty => Difficulty.Classic;
    public override IEnumerable<Cell> CreateObstacles(int width, int height) => Array.Empty<Cell>();
}
public sealed class HardRules : GameRules
{
    public override Difficulty Difficulty => Difficulty.Hard;
    public override IEnumerable<Cell> CreateObstacles(int width, int height)
    {
        // Four short wall segments, away from the initial body.
        int cx = width / 2, cy = height / 2;
        for (int i = 0; i < 3; i++)
        {
            yield return new Cell(width / 4, height / 4 + i);
            yield return new Cell(width - 1 - width / 4, height - 1 - height / 4 - i);
            yield return new Cell(cx + 2 + i, cy);
            yield return new Cell(cx - 2 - i, height - 3);
        }
    }
}
