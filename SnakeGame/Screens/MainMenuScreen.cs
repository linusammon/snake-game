using SnakeGame.Game;

namespace SnakeGame.Screens;

class MainMenuScreen(Round? round) : MenuScreen
{
    protected override string? Hints => "[↑↓] Navigate | [Enter] Select | [Esc] Quit";

    protected override string[] Header => ["SNAKE GAME"];

    protected override List<MenuItem> Items { get; } =
    [
        new("New Game") { Select = () => new GameScreen(null) },
        .. round is null
            ? Array.Empty<MenuItem>()
            : [new("Resume Game") { Select = () => new GameScreen(round) }],
        new("Settings") { Select = () => new SettingsMenuScreen(round) },
    ];

    protected override Screen? Back() => null;
}
