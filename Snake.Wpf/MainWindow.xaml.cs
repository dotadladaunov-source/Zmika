using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Controls;
using System.Windows.Threading;
using Snake.Core;

namespace Snake.Wpf;

public partial class MainWindow : Window
{
    private readonly Game game = new();
    private readonly Records records;
    private readonly RecordStorage storage = new(System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SnakeCourse", "records.json"));
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(150) };
    public MainWindow()
    {
        InitializeComponent();
        records = storage.Load(out string? warning);
        SaveStatus.Text = warning ?? "";
        game.Changed += (_, _) =>
        {
            if (records.Update(game.Difficulty, game.Score))
                SaveStatus.Text = storage.Save(records) ? "" : "Рекорд в памяти. Не удалось сохранить файл.";
            Render();
        };
        timer.Tick += (_, _) => game.Tick();
        Closed += (_, _) => timer.Stop();
        Render();
    }
    private void NewGame(object sender, RoutedEventArgs e)
    {
        timer.Stop(); game.Reset(ModeBox.SelectedIndex == 1 ? new HardRules() : new ClassicRules()); game.Start(); timer.Start(); Keyboard.Focus(this);
    }
    private void OnKey(object sender, KeyEventArgs e)
    {
        Direction? direction = e.Key switch {
            Key.Up => Direction.Up, Key.Down => Direction.Down,
            Key.Left => Direction.Left, Key.Right => Direction.Right, _ => null };
        if (direction is not null && game.State == GameState.Running && !ModeBox.IsDropDownOpen) { game.Turn(direction.Value); e.Handled = true; }
    }
    private void Render()
    {
        Board.Children.Clear();
        for (int y = 0; y < game.Height; y++)
            for (int x = 0; x < game.Width; x++)
                DrawTile(new Cell(x,y), (x+y)%2 == 0 ? Color.FromRgb(36,60,49) : Color.FromRgb(39,65,53));
        foreach (var cell in game.Obstacles) Draw(cell, new SolidColorBrush(Color.FromRgb(127,143,143)));
        if (game.Food is Cell food) Draw(food, new SolidColorBrush(Color.FromRgb(255,172,99)), true);
        foreach (var cell in game.Snake.Cells) Draw(cell, cell == game.Snake.Head ? new SolidColorBrush(Color.FromRgb(157,242,178)) : new SolidColorBrush(Color.FromRgb(88,191,125)));
        ScoreText.Text = game.Score.ToString();
        ClassicBest.Text = records.Classic.ToString(); HardBest.Text = records.Hard.ToString();
        StatusText.Text = game.State switch {
            GameState.Ready => "Нажмите «Новая игра»", GameState.Running => game.Difficulty == Difficulty.Classic ? "Классический: игра идёт" : "Сложный: игра идёт",
            GameState.Won => "Победа!", _ => "Игра окончена" };
        if (game.State is GameState.Lost or GameState.Won) timer.Stop();
    }
    private void DrawTile(Cell cell, Color color)
    {
        var tile = new Rectangle { Width = 20, Height = 20, Fill = new SolidColorBrush(color) };
        Canvas.SetLeft(tile, cell.X * 20); Canvas.SetTop(tile, cell.Y * 20); Board.Children.Add(tile);
    }
    private void Draw(Cell cell, Brush brush, bool round = false)
    {
        Shape shape = round ? new Ellipse() : new Rectangle { RadiusX = 4, RadiusY = 4 };
        shape.Width = shape.Height = 18; shape.Fill = brush;
        Canvas.SetLeft(shape, cell.X * 20 + 1); Canvas.SetTop(shape, cell.Y * 20 + 1); Board.Children.Add(shape);
    }
}
