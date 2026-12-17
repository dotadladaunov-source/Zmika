namespace Snake.Core;

public readonly record struct Cell(int X, int Y);
public enum Direction { Up, Down, Left, Right }
public enum GameState { Ready, Running, Lost, Won }

public sealed class SnakeBody
{
    private readonly List<Cell> cells;
    private readonly System.Collections.ObjectModel.ReadOnlyCollection<Cell> view;
    public SnakeBody(IEnumerable<Cell> initial) { cells = new(initial); view = cells.AsReadOnly(); }
    public IReadOnlyList<Cell> Cells => view;
    public Cell Head => cells[0];
    internal bool Hits(Cell next, bool growing) =>
        cells.Take(growing ? cells.Count : cells.Count - 1).Contains(next);
    internal void Move(Cell next, bool grow)
    {
        cells.Insert(0, next);
        if (!grow) cells.RemoveAt(cells.Count - 1);
    }
}

public sealed class Game
{
    private readonly Random random;
    private GameRules rules;
    private IReadOnlyList<Cell> obstacles = Array.Empty<Cell>();
    public Difficulty Difficulty => rules.Difficulty;
    public IReadOnlyList<Cell> Obstacles => obstacles;
    private Direction direction, pending;
    private bool turnQueued;
    public int Width { get; }
    public int Height { get; }
    public SnakeBody Snake { get; private set; }
    public Cell? Food { get; private set; }
    public int Score { get; private set; }
    public GameState State { get; private set; }
    public event EventHandler? Changed;
    public Game(int width = 24, int height = 20, Random? random = null, GameRules? rules = null)
    {
        if (width < 6 || height < 4) throw new ArgumentOutOfRangeException(nameof(width));
        Width = width; Height = height; this.random = random ?? new Random(); this.rules = rules ?? new ClassicRules();
        Snake = NewBody(); Reset();
    }
    private SnakeBody NewBody() => new(new[] {
        new Cell(Width / 2, Height / 2), new Cell(Width / 2 - 1, Height / 2),
        new Cell(Width / 2 - 2, Height / 2) });
    public void Reset(GameRules? newRules = null)
    {
        if (newRules is not null) rules = newRules;
        Snake = NewBody();
        obstacles = Array.AsReadOnly(rules.CreateObstacles(Width, Height)
            .Where(c => c.X >= 0 && c.X < Width && c.Y >= 0 && c.Y < Height && !Snake.Cells.Contains(c))
            .Distinct().ToArray());
        Score = 0; direction = pending = Direction.Right;
        turnQueued = false; State = GameState.Ready; SpawnFood(); Changed?.Invoke(this, EventArgs.Empty);
    }
    public void Start()
    {
        if (State != GameState.Ready) return;
        State = GameState.Running; Changed?.Invoke(this, EventArgs.Empty);
    }
    public void Turn(Direction next)
    {
        if (State != GameState.Running || turnQueued || next == direction || !Enum.IsDefined(next)) return;
        if ((direction, next) is (Direction.Up, Direction.Down) or (Direction.Down, Direction.Up)
            or (Direction.Left, Direction.Right) or (Direction.Right, Direction.Left)) return;
        pending = next; turnQueued = true;
    }
    public void Tick()
    {
        if (State != GameState.Running) return;
        direction = pending; turnQueued = false;
        Cell head = Snake.Head;
        Cell next = direction switch {
            Direction.Up => head with { Y = head.Y - 1 }, Direction.Down => head with { Y = head.Y + 1 },
            Direction.Left => head with { X = head.X - 1 }, _ => head with { X = head.X + 1 } };
        bool grow = next == Food;
        if (next.X < 0 || next.X >= Width || next.Y < 0 || next.Y >= Height || obstacles.Contains(next) || Snake.Hits(next, grow))
            State = GameState.Lost;
        else
        {
            Snake.Move(next, grow);
            if (grow) { Score++; SpawnFood(); if (Food is null) State = GameState.Won; }
        }
        Changed?.Invoke(this, EventArgs.Empty);
    }
    private void SpawnFood()
    {
        var free = (from y in Enumerable.Range(0, Height)
                    from x in Enumerable.Range(0, Width)
                    select new Cell(x, y)).Where(c => !Snake.Cells.Contains(c) && !obstacles.Contains(c)).ToArray();
        Food = free.Length == 0 ? null : free[random.Next(free.Length)];
    }
}
