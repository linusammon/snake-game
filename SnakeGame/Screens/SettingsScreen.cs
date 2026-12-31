namespace SnakeGame.Screens;

using Game;
using SnakeGame.Terminal;

// TODO: extract nearly identical menu logic into its own abstract MenuScreen class
class SettingsScreen(Round? round) : Screen
{
    record Option(string Text, Func<string> Value, Action Increment, Action Decrement);

    readonly List<Option> _options =
    [
        new(
            "Board Size",
            () => Settings.BoardSize.ToString(),
            () => Settings.BoardSize++,
            () =>
            {
                int newBoardSize = Math.Max(Settings.BoardSize - 1, 5);
                int positions = newBoardSize * newBoardSize;
                if (Settings.MaxApples + Settings.StartLength <= positions)
                    Settings.BoardSize = newBoardSize;
            }
        ),
        new(
            "Move Delay in ms",
            () => Settings.TickIntervalMs.ToString(),
            () => Settings.TickIntervalMs += 10,
            () => Settings.TickIntervalMs = Math.Max(Settings.TickIntervalMs - 10, 10)
        ),
        new(
            "Starting Length",
            () => Settings.StartLength.ToString(),
            () =>
            {
                int newInitialSnakeLength = Settings.StartLength + 1;
                int positions = Settings.BoardSize * Settings.BoardSize;
                if (newInitialSnakeLength + Settings.MaxApples <= positions)
                    Settings.StartLength = newInitialSnakeLength;
            },
            () => Settings.StartLength = Math.Max(Settings.StartLength - 1, 1)
        ),
        new(
            "Max Apples",
            () => Settings.MaxApples.ToString(),
            () =>
            {
                int newApples = Settings.MaxApples + 1;
                int positions = Settings.BoardSize * Settings.BoardSize;
                if (newApples + Settings.StartLength <= positions)
                    Settings.MaxApples = newApples;
            },
            () => Settings.MaxApples = Math.Max(Settings.MaxApples - 1, 1)
        ),
        new(
            "Wrap around the board",
            () => Settings.WrapAround.ToString(),
            () => Settings.WrapAround = !Settings.WrapAround,
            () => Settings.WrapAround = !Settings.WrapAround
        ),
    ];

    int _selected = 0;

    protected override void Draw()
    {
        Text.WriteLine(-_options.Count * 3 / 2 - 2, "SETTINGS");

        Refresh();
    }

    protected override void Refresh()
    {
        _selected = Math.Clamp(_selected, 0, _options.Count - 1);

        string[] lines =
        [
            .. _options.SelectMany(
                (option, i) =>
                    new[]
                    {
                        i == _selected ? $"> {option.Text} <" : option.Text,
                        option.Value(),
                        "",
                    }
            ),
        ];

        Text.WriteLines(-_options.Count * 3 / 2, lines);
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
            case ConsoleKey.RightArrow:
                _options[_selected].Increment();
                NeedsRefresh = true;
                break;
            case ConsoleKey.LeftArrow:
                _options[_selected].Decrement();
                NeedsRefresh = true;
                break;
            case ConsoleKey.Escape:
                return new MainMenu(round);
        }

        return this;
    }
}
