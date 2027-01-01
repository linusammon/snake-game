using SnakeGame.Game;
using SnakeGame.Storage;

namespace SnakeGame.Screens;

class SettingsMenuScreen(Round? round) : MenuScreen
{
    protected override string? Hints => "[↑↓] Navigate | [←→] Change | [Esc] Back";

    protected override string[] Header => ["SETTINGS"];

    protected override List<MenuItem> Items { get; } =
    [
        new("Board Size")
        {
            Value = () => Settings.Current.BoardSize.ToString(),
            Change = step =>
            {
                Settings current = Settings.Current;
                int size = Math.Max(current.BoardSize + step, 5);
                if (Fits(size, current.StartLength, current.MaxApples))
                    current.BoardSize = size;
            },
        },
        new("Move Delay in ms")
        {
            Value = () => Settings.Current.TickIntervalMs.ToString(),
            Change = step =>
            {
                Settings current = Settings.Current;
                current.TickIntervalMs = Math.Max(current.TickIntervalMs + step * 10, 10);
            },
        },
        new("Starting Length")
        {
            Value = () => Settings.Current.StartLength.ToString(),
            Change = step =>
            {
                Settings current = Settings.Current;
                int length = Math.Max(current.StartLength + step, 1);
                if (Fits(current.BoardSize, length, current.MaxApples))
                    current.StartLength = length;
            },
        },
        new("Max Apples")
        {
            Value = () => Settings.Current.MaxApples.ToString(),
            Change = step =>
            {
                Settings current = Settings.Current;
                int apples = Math.Max(current.MaxApples + step, 1);
                if (Fits(current.BoardSize, current.StartLength, apples))
                    current.MaxApples = apples;
            },
        },
        new("Wrap around the board")
        {
            Value = () => Settings.Current.WrapAround.ToString(),
            Change = _ =>
            {
                Settings.Current.WrapAround = !Settings.Current.WrapAround;
            },
        },
    ];

    protected override Screen? Back()
    {
        JsonStore.Save<Settings>(JsonStore.SettingsFile, Settings.Current);
        return new MainMenuScreen(round);
    }

    static bool Fits(int size, int length, int apples) => length + apples <= size * size;
}
