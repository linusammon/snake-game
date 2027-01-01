namespace SnakeGame.Screens;

class GameOverMenuScreen(int score) : MenuScreen
{
    protected override string[] Header => ["GAME OVER!", "", $"Score: {score}"];

    protected override List<MenuItem> Items { get; } =
    [
        new("Play Again") { Select = () => new GameScreen(null) },
        new("Main Menu") { Select = () => new MainMenuScreen(null) },
    ];

    protected override Screen? Back() => new MainMenuScreen(null);
}
