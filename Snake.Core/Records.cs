namespace Snake.Core;

/// <summary>Independent personal bests for the two game modes.</summary>
public sealed class Records
{
    public int Classic { get; private set; }
    public int Hard { get; private set; }
    public Records(int classic = 0, int hard = 0)
    {
        Classic = Math.Max(0, classic); Hard = Math.Max(0, hard);
    }
    public int Best(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Classic => Classic, Difficulty.Hard => Hard,
        _ => throw new ArgumentOutOfRangeException(nameof(difficulty))
    };
    public bool Update(Difficulty difficulty, int score)
    {
        if (score <= Best(difficulty)) return false;
        if (difficulty == Difficulty.Classic) Classic = score; else Hard = score;
        return true;
    }
}
