namespace SnakeGame.Screens;

using Game;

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

    // TODO: refactor line nr magic

    protected override void Draw()
    {
        Console.SetCursorPosition(0, Console.WindowHeight / 2 - 3 - _options.Count); // TODO: Extract into helper function that vertically centers the cursor with a given offset
        Console.WriteLine(Program.Center("SETTINGS"));

        Refresh();
    }

    protected override void Refresh()
    {
        _selected = Math.Clamp(_selected, 0, _options.Count - 1);

        int row = Console.WindowHeight / 2 - _options.Count - 3;

        for (int i = 0; i < _options.Count; i++)
        {
            bool isSelected = i == _selected;

            Console.SetCursorPosition(0, row += 3); // TODO: Extract into helper function that vertically centers the cursor with a given offset
            Console.WriteLine( // TODO: move selected pre- and suffix into own method
                Program.Center(
                    $"{(isSelected ? "> " : "")}{_options[i].Text}{(isSelected ? " <" : "")}"
                )
            );
            Console.WriteLine(Program.Center(_options[i].Value()));
        }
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
