namespace SnakeGame.Screens;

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

    // TODO: refactor line nr magic

    protected override void Draw()
    {
        int row = Console.WindowHeight / 2 - 2 - _options.Count / 2; // TODO: Extract into helper function that vertically centers the cursor with a given offset

        Console.SetCursorPosition(0, row);
        Console.Write(Program.Center("GAME OVER!"));
        Console.SetCursorPosition(0, row += 2);
        Console.WriteLine(Program.Center($"Score: {score}"));

        Refresh();
    }

    protected override void Refresh()
    {
        _selected = Math.Clamp(_selected, 0, _options.Count - 1);

        Console.SetCursorPosition(0, Console.WindowHeight / 2 - _options.Count / 2 + 2); // TODO: Extract into helper function that vertically centers the cursor with a given offset
        for (int i = 0; i < _options.Count; i++)
        {
            bool isSelected = i == _selected;
            Console.WriteLine(
                Program.Center( // TODO: move selected pre- and suffix into own method
                    $"{(isSelected ? "> " : "")}{_options[i].Text}{(isSelected ? " <" : "")}"
                )
            );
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
            case ConsoleKey.Enter:
                return _options[_selected].Next();
        }
        return this;
    }
}
