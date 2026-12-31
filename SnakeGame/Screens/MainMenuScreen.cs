namespace SnakeGame.Screens;

using Game;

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

    // TODO: refactor line nr magic
    protected override void Draw()
    {
        Console.SetCursorPosition(0, Console.WindowHeight / 2 - VisibleOptions.Count / 2 - 2); // TODO: Extract into helper function that vertically centers the cursor with a given offset
        Console.WriteLine(Program.Center("SNAKE GAME"));

        Refresh();
    }

    protected override void Refresh()
    {
        _selected = Math.Clamp(_selected, 0, VisibleOptions.Count - 1);

        Console.SetCursorPosition(0, Console.WindowHeight / 2 - VisibleOptions.Count / 2); // TODO: Extract into helper function that vertically centers the cursor with a given offset
        for (int i = 0; i < VisibleOptions.Count; i++)
        {
            bool isSelected = i == _selected;

            Console.WriteLine(
                Program.Center(
                    $"{(isSelected ? "> " : "")}{VisibleOptions[i].Text}{(isSelected ? " <" : "")}"
                )
            );
        }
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
