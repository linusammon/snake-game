using SnakeGame.Game;

namespace SnakeGame.Screens;

class SettingsMenuScreen(Round? round) : MenuScreen
{
    protected override string? Hints => "[↑↓] Navigate | [←→] Change | [Esc] Back";

    protected override string[] Header => ["SETTINGS"];

    protected override List<MenuItem> Items { get; } =
    [
        new("Board Size")
        {
            Value = () => Settings.BoardSize.ToString(),
            Change = step =>
            {
                int size = Math.Max(Settings.BoardSize + step, 5);
                if (Fits(size, Settings.StartLength, Settings.MaxApples))
                    Settings.BoardSize = size;
            },
        },
        new("Move Delay in ms")
        {
            Value = () => Settings.TickIntervalMs.ToString(),
            Change = step =>
                Settings.TickIntervalMs = Math.Max(Settings.TickIntervalMs + step * 10, 10),
        },
        new("Starting Length")
        {
            Value = () => Settings.StartLength.ToString(),
            Change = step =>
            {
                int length = Math.Max(Settings.StartLength + step, 1);
                if (Fits(Settings.BoardSize, length, Settings.MaxApples))
                    Settings.StartLength = length;
            },
        },
        new("Max Apples")
        {
            Value = () => Settings.MaxApples.ToString(),
            Change = step =>
            {
                int apples = Math.Max(Settings.MaxApples + step, 1);
                if (Fits(Settings.BoardSize, Settings.StartLength, apples))
                    Settings.MaxApples = apples;
            },
        },
        new("Wrap around the board")
        {
            Value = () => Settings.WrapAround.ToString(),
            Change = _ => Settings.WrapAround = !Settings.WrapAround,
        },
    ];

    protected override Screen? Back() => new MainMenuScreen(round);

    static bool Fits(int size, int length, int apples) => length + apples <= size * size;
}
