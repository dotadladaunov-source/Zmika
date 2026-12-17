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
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(150) };
    public MainWindow()
    {
        InitializeComponent();
        game.Changed += (_, _) => Render();
        timer.Tick += (_, _) => game.Tick();
        Closed += (_, _) => timer.Stop();
        Render();
    }
    private void NewGame(object sender, RoutedEventArgs e)
    {
        timer.Stop(); game.Reset(); game.Start(); timer.Start(); Keyboard.Focus(this);
    }
    private void OnKey(object sender, KeyEventArgs e)
    {
        Direction? direction = e.Key switch {
            Key.Up => Direction.Up, Key.Down => Direction.Down,
            Key.Left => Direction.Left, Key.Right => Direction.Right, _ => null };
        if (direction is not null) { game.Turn(direction.Value); e.Handled = true; }
    }
    private void Render()
    {
        Board.Children.Clear();
        if (game.Food is Cell food) Draw(food, Brushes.Coral);
        foreach (var cell in game.Snake.Cells) Draw(cell, cell == game.Snake.Head ? Brushes.LimeGreen : Brushes.ForestGreen);
        ScoreText.Text = $"Счёт: {game.Score}";
        StatusText.Text = game.State switch {
            GameState.Ready => "Нажмите «Новая игра»", GameState.Running => "Управление стрелками",
            GameState.Won => "Победа!", _ => "Игра окончена" };
        if (game.State is GameState.Lost or GameState.Won) timer.Stop();
    }
    private void Draw(Cell cell, Brush brush)
    {
        var shape = new Rectangle { Width = 19, Height = 19, Fill = brush };
        Canvas.SetLeft(shape, cell.X * 20); Canvas.SetTop(shape, cell.Y * 20); Board.Children.Add(shape);
    }
}
