namespace SnakeGame.Screens;

using Terminal;

// TODO: extract nearly identical menu logic into its own abstract MenuScreen class
class EndScreen(int score) : Screen
{
    record Option(string Text, Func<Screen?> Next);

    readonly List<Option> _options =
    [
        new("Play Again", () => new GameScreen(null)),
        new("Main Menu", () => new MainMenu(null)),
    ];

    int _selected = 0;

    protected override void Draw()
    {
        Text.WriteLines(-_options.Count / 2 - 3, "GAME OVER!", $"Score: {score}");

        Refresh();
    }

    protected override void Refresh()
    {
        _selected = Math.Clamp(_selected, 0, _options.Count - 1);

        string[] lines =
        [
            .. _options.Select((option, i) => i == _selected ? $"> {option.Text} <" : option.Text),
        ];

        Text.WriteLines(-_options.Count / 2, lines);
    }

    protected override Screen? Handle(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                _selected = (_selected + _options.Count - 1) % _options.Count;
                NeedsRefresh = true;
                break;
            case ConsoleKey.DownArrow:
                _selected = (_selected + _options.Count + 1) % _options.Count;
                NeedsRefresh = true;
                break;
            case ConsoleKey.Enter:
                return _options[_selected].Next();
        }
        return this;
    }
}
