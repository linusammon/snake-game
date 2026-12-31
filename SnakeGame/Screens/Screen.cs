namespace SnakeGame.Screens;

abstract class Screen
{
    protected bool NeedsRefresh { get; set; }

    (int height, int width) _previousWindow;

    public async Task<Screen?> Run()
    {
        using PeriodicTimer timer = new(TimeSpan.FromMilliseconds(10));
        Screen? next = this;

        while (await timer.WaitForNextTickAsync())
        {
            while (Console.KeyAvailable && next == this)
                next = Handle(Console.ReadKey(true).Key);

            if (next == this)
                next = Update();

            if (next != this)
            {
                _previousWindow = (0, 0);
                return next;
            }

            // TODO: check for and handle too small window sizes
            if (Resized())
            {
                Console.Clear();
                Draw();
                _previousWindow = (Console.WindowHeight, Console.WindowWidth);
                NeedsRefresh = false;
            }

            if (NeedsRefresh)
            {
                Refresh();
                NeedsRefresh = false;
            }
        }

        return null;
    }

    private bool Resized() => (Console.WindowHeight, Console.WindowWidth) != _previousWindow;

    protected abstract void Draw();

    protected virtual void Refresh() { }

    protected abstract Screen? Handle(ConsoleKey key);

    protected virtual Screen? Update()
    {
        return this;
    }
}
