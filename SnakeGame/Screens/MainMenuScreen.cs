namespace SnakeGame.Screens;

using Game;
using SnakeGame.Terminal;

// TODO: extract nearly identical menu logic into its own abstract MenuScreen class
class MainMenu(Round? round) : Screen
{
    record Option(string Text, Func<bool> IsVisible, Func<Screen?> Next);

    readonly List<Option> _options =
    [
        new("New Game", () => true, () => new GameScreen(null)),
        new("Resume Game", () => round is not null, () => new GameScreen(round)),
        new("Settings", () => true, () => new SettingsScreen(round)),
    ];

    // TODO: dont build a new list everytime this gets called
    List<Option> VisibleOptions => [.. _options.Where(option => option.IsVisible())];

    int _selected = 0;

    protected override void Draw()
    {
        Text.WriteLine(-VisibleOptions.Count / 2 - 2, "SNAKE GAME");

        Refresh();
    }

    protected override void Refresh()
    {
        _selected = Math.Clamp(_selected, 0, VisibleOptions.Count - 1);

        string[] lines =
        [
            .. VisibleOptions.Select(
                (option, i) => i == _selected ? $"> {option.Text} <" : option.Text
            ),
        ];

        Text.WriteLines(-VisibleOptions.Count / 2, lines);
    }

    protected override Screen? Handle(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                _selected = (_selected + VisibleOptions.Count - 1) % VisibleOptions.Count;
                NeedsRefresh = true;
                break;
            case ConsoleKey.DownArrow:
                _selected = (_selected + VisibleOptions.Count + 1) % VisibleOptions.Count;
                NeedsRefresh = true;
                break;
            case ConsoleKey.Enter:
                return VisibleOptions[_selected].Next();
        }
        return this;
    }
}
