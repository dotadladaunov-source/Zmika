using Snake.Core;

int passed = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAIL: " + name);
    Console.WriteLine("PASS: " + name); passed++;
}
var g = new Game(8, 6, new Random(7));
Check(g.State == GameState.Ready && g.Score == 0 && g.Snake.Cells.Count == 3, "initial state");
Check(g.Food.HasValue && !g.Snake.Cells.Contains(g.Food.Value), "food outside snake");
int actions = 0; g.Changed += (_, _) => actions++;
g.Start(); var head = g.Snake.Head;
g.Turn(Direction.Left); g.Tick();
Check(g.Snake.Head.X == head.X + 1, "reverse blocked");
g.Turn(Direction.Up); g.Turn(Direction.Left); head = g.Snake.Head; g.Tick();
Check(g.Snake.Head == head with { Y = head.Y - 1 }, "only one turn per tick");
while (g.State == GameState.Running) g.Tick();
Check(g.State == GameState.Lost, "wall collision");
Check(actions >= 4, "change events");
g.Reset(); Check(g.State == GameState.Ready && g.Score == 0 && g.Snake.Cells.Count == 3, "reset");
// Deterministic placement by free-cell index.
var foodRight = new Game(8,6,new FixedRandom(26));
Check(foodRight.Food == new Cell(5,3), "deterministic food");
foodRight.Start(); foodRight.Tick();
Check(foodRight.Score == 1 && foodRight.Snake.Cells.Count == 4, "growth and score");
Check(foodRight.Food.HasValue && !foodRight.Snake.Cells.Contains(foodRight.Food.Value), "respawn free");
var self = new Game(8,6,new SequenceRandom(26,21,20,0));
self.Start(); self.Tick(); self.Turn(Direction.Up); self.Tick();
self.Turn(Direction.Left); self.Tick();
Check(self.Score == 3, "three consecutive food pickups");
self.Turn(Direction.Down); self.Tick();
Check(self.State == GameState.Lost, "self collision");
var hard = new Game(24,20,new Random(5),new HardRules());
Check(hard.Obstacles.Count > 0 && hard.Difficulty == Difficulty.Hard, "hard rules spawn obstacles");
Check(!hard.Obstacles.Intersect(hard.Snake.Cells).Any() && !hard.Obstacles.Contains(hard.Food!.Value), "spawn safety");
hard.Start(); hard.Tick(); hard.Tick();
Check(hard.State == GameState.Lost, "obstacle collision");
hard.Reset(new ClassicRules());
Check(hard.Difficulty == Difficulty.Classic && hard.Obstacles.Count == 0, "classic has no obstacles");
var records = new Records();
Check(records.Update(Difficulty.Classic, 6), "new classic best");
Check(!records.Update(Difficulty.Classic, 4) && records.Classic == 6, "lower score ignored");
Check(records.Update(Difficulty.Hard, 3) && records.Hard == 3 && records.Classic == 6, "independent records");
Check(!records.Update(Difficulty.Hard, 3), "equal score ignored");
Check(new Records(-2,-3).Best(Difficulty.Hard) == 0, "negative initial values clamped");
Console.WriteLine($"Passed: {passed}");
sealed class FixedRandom(int index) : Random { public override int Next(int maxValue) => index % maxValue; }

sealed class SequenceRandom(params int[] indices) : Random { private int n; public override int Next(int maxValue) => indices[Math.Min(n++, indices.Length - 1)] % maxValue; }
