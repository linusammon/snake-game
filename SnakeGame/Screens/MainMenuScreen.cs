using SnakeGame.Storage;

namespace SnakeGame.Screens;

class MainMenuScreen : MenuScreen
{
    protected override string? Hints => "[Up/Down] Navigate | [Enter] Select | [Esc] Quit";

    protected override string[] Header { get; } = BuildHeader();

    protected override List<MenuItem> Items { get; } =
    [
        new("New Game") { Select = () => new GameScreen(null) },
        new("Resume Game") { Select = () => new ResumeMenuScreen() },
        new("Settings") { Select = () => new SettingsMenuScreen() },
    ];

    protected override Screen? Back() => null;

    static string[] BuildHeader()
    {
        int highScore = JsonStore.Load<int>(JsonStore.HighScoreFile, 0);

        return highScore == 0 ? ["SNAKE GAME"] : ["SNAKE GAME", "", $"High Score: {highScore}"];
    }
}
