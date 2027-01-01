using SnakeGame.Terminal;

namespace SnakeGame.Screens;

class ResizeScreen(Screen prev) : Screen
{
    public override Size MinSize => new(0, 0);

    protected override void Draw()
    {
        Console.Clear();
        Text.WriteLines(
            0,
            "Please resize your console",
            $"to at least {prev.MinSize.Width} x {prev.MinSize.Height}"
        );
    }

    protected override Screen? Update() => Size.Get().IsSmallerThan(prev.MinSize) ? this : prev;

    protected override Screen? Handle(ConsoleKey key) => key == ConsoleKey.Escape ? null : this;
}
