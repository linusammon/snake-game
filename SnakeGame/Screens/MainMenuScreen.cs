using SnakeGame.Game;
using SnakeGame.Storage;

namespace SnakeGame.Screens;

class MainMenuScreen(Round? round) : MenuScreen
{
    protected override string? Hints => "[↑↓] Navigate | [Enter] Select | [Esc] Quit";

    protected override string[] Header { get; } = BuildHeader();

    protected override List<MenuItem> Items { get; } =
    [
        new("New Game") { Select = () => new GameScreen(null) },
        .. round is null
            ? Array.Empty<MenuItem>()
            : [new("Resume Game") { Select = () => new GameScreen(round) }],
        new("Settings") { Select = () => new SettingsMenuScreen(round) },
    ];

    protected override Screen? Back() => null;

    static string[] BuildHeader()
    {
        int highScore = JsonStore.Load<int>(JsonStore.HighScoreFile, 0);

        return highScore == 0 ? ["SNAKE GAME"] : ["SNAKE GAME", "", $"High Score: {highScore}"];
    }
}
