using SnakeGame.Terminal;

namespace SnakeGame.Screens;

abstract class Screen
{
    public abstract Size MinSize { get; }
    protected virtual string? Hints => null;

    Size? _prevSize;

    public async Task<Screen?> Run()
    {
        using PeriodicTimer timer = new(TimeSpan.FromMilliseconds(10));
        Screen? next = this;

        while (await timer.WaitForNextTickAsync())
        {
            Size currentSize = Size.Get();
            if (_prevSize != currentSize)
            {
                if (currentSize.IsSmallerThan(MinSize))
                {
                    _prevSize = null;
                    return new ResizeScreen(this);
                }

                Console.Clear();
                Draw();

                if (Hints is not null)
                    Text.WriteLine((Console.WindowHeight - 1) / 2, Hints);

                _prevSize = currentSize;
            }

            while (Console.KeyAvailable && next == this)
                next = Handle(Console.ReadKey(true).Key);

            if (next == this)
                next = Update();

            if (next != this)
            {
                _prevSize = null;
                return next;
            }
        }

        return null;
    }

    protected abstract void Draw();

    protected abstract Screen? Handle(ConsoleKey key);

    protected virtual Screen? Update() => this;
}
