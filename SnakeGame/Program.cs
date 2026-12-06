namespace SnakeGame;

using System.Drawing;

public record GameSettings
{
    public int BoardSize { get; set; }
    public int TickSpeed { get; set; }
    public int InitialSnakeLength { get; set; }

    public GameSettings(int boardSize, int tickSpeed, int initialSnakeLength)
    {
        BoardSize = boardSize;
        TickSpeed = tickSpeed;
        InitialSnakeLength = initialSnakeLength;
    }
}

class SnakeGame
{
    public static readonly GameSettings _settings = new(20, 200, 3);

    static async Task Main(string[] args)
    {
        Console.CursorVisible = false;

        Screen? _current = new Menu(null);

        while (true)
        {
            _current = await _current.Run();
            if (_current is null)
                return;
        }
    }

    public static string Center(string text)
    {
        return text.PadLeft(Console.WindowWidth / 2 + text.Length / 2)
            .PadRight(Console.WindowWidth);
    }
}

abstract class Screen
{
    protected bool refresh = false;

    (int height, int width) prevWindow;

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
                prevWindow = (0, 0);
                return next;
            }

            // TODO: check for and handle too small window sizes
            if (Resized())
            {
                Console.Clear();
                Draw();
                prevWindow = (Console.WindowHeight, Console.WindowWidth);
                refresh = false;
            }

            if (refresh)
            {
                Refresh();
                refresh = false;
            }
        }

        return null;
    }

    private bool Resized() => (Console.WindowHeight, Console.WindowWidth) != prevWindow;

    protected abstract void Draw();

    protected virtual void Refresh() { }

    protected abstract Screen? Handle(ConsoleKey key);

    protected virtual Screen? Update()
    {
        return this;
    }
}

class Menu(GameScreen? _game) : Screen
{
    record Option(string Text, Func<bool> IsVisible, Func<Screen?> Next);

    readonly List<Option> options =
    [
        new("New Game", () => true, () => new GameScreen(SnakeGame._settings)),
        new("Resume Game", () => _game is not null, () => _game),
        new("Settings", () => true, () => new SettingsScreen()),
    ];

    List<Option> VisibleOptions => [.. options.Where(option => option.IsVisible())];

    int _selected = 0;

    // TODO: refactor line nr magic

    protected override void Draw()
    {
        Console.SetCursorPosition(0, Console.WindowHeight / 2 - VisibleOptions.Count / 2 - 2);
        Console.WriteLine(SnakeGame.Center("SNAKE GAME"));

        Refresh();
    }

    protected override void Refresh()
    {
        _selected = Math.Clamp(_selected, 0, VisibleOptions.Count - 1);

        Console.SetCursorPosition(0, Console.WindowHeight / 2 - VisibleOptions.Count / 2);
        for (int i = 0; i < VisibleOptions.Count; i++)
        {
            bool isSelected = i == _selected;

            Console.WriteLine(
                SnakeGame.Center(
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
                refresh = true;
                break;
            case ConsoleKey.DownArrow:
                _selected = (_selected + VisibleOptions.Count + 1) % VisibleOptions.Count;
                refresh = true;
                break;
            case ConsoleKey.Enter:
                return VisibleOptions[_selected].Next();
        }
        return this;
    }
}

class SettingsScreen() : Screen
{
    record Option(string Text, Func<string> Value, Action Increment, Action Decrement);

    static readonly List<Option> options =
    [
        new(
            "Game Size",
            () => SnakeGame._settings.BoardSize.ToString(),
            () => SnakeGame._settings.BoardSize++,
            () => SnakeGame._settings.BoardSize = Math.Max(--SnakeGame._settings.BoardSize, 0)
        ),
        new(
            "Game Tick Speed (ms)",
            () => SnakeGame._settings.TickSpeed.ToString(),
            () => SnakeGame._settings.TickSpeed += 10,
            () => SnakeGame._settings.TickSpeed = Math.Max(SnakeGame._settings.TickSpeed -= 10, 10)
        ),
        new(
            "Initial Snake Length",
            () => SnakeGame._settings.InitialSnakeLength.ToString(),
            () => SnakeGame._settings.InitialSnakeLength++,
            () =>
                SnakeGame._settings.InitialSnakeLength = Math.Max(
                    --SnakeGame._settings.InitialSnakeLength,
                    0
                )
        ),
    ];

    static readonly int optionsCount = options.Count;

    int _selected = 0;

    // TODO: refactor line nr magic

    protected override void Draw()
    {
        Console.SetCursorPosition(0, Console.WindowHeight / 2 - 3 - optionsCount);
        Console.WriteLine(SnakeGame.Center("SETTINGS"));

        Refresh();
    }

    protected override void Refresh()
    {
        _selected = Math.Clamp(_selected, 0, optionsCount - 1);

        int row = Console.WindowHeight / 2 - 3 - optionsCount;

        for (int i = 0; i < optionsCount; i++)
        {
            bool isSelected = i == _selected;

            Console.SetCursorPosition(0, row += 3);
            Console.WriteLine( // TODO: move selected pre- and suffix into own method
                SnakeGame.Center(
                    $"{(isSelected ? "> " : "")}{options[i].Text}{(isSelected ? " <" : "")}"
                )
            );
            Console.WriteLine(SnakeGame.Center(options[i].Value()));
        }
    }

    protected override Screen? Handle(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                _selected = (_selected + options.Count - 1) % options.Count;
                refresh = true;
                break;
            case ConsoleKey.DownArrow:
                _selected = (_selected + options.Count + 1) % options.Count;
                refresh = true;
                break;
            case ConsoleKey.RightArrow:
                options[_selected].Increment();
                refresh = true;
                break;
            case ConsoleKey.LeftArrow:
                options[_selected].Decrement();
                refresh = true;
                break;
            case ConsoleKey.Escape:
                return new Menu(null); // TODO: figure out how to best pass shit around
        }

        return this;
    }
}

class GameOverScreen(int score) : Screen
{
    record Option(string Text, Func<Screen?> Next);

    static readonly List<Option> options =
    [
        new("Play Again", () => new GameScreen(SnakeGame._settings)),
        new("Main Menu", () => new Menu(null)),
    ];

    static readonly int optionsCount = options.Count;

    int _selected = 0;

    // TODO: refactor line nr magic

    protected override void Draw()
    {
        int row = Console.WindowHeight / 2 - 2 - optionsCount / 2;

        Console.SetCursorPosition(0, row);
        Console.Write(SnakeGame.Center("GAME OVER!"));
        Console.SetCursorPosition(0, row += 2);
        Console.WriteLine(SnakeGame.Center($"Score: {score}"));

        Refresh();
    }

    protected override void Refresh()
    {
        _selected = Math.Clamp(_selected, 0, optionsCount - 1);

        Console.SetCursorPosition(0, Console.WindowHeight / 2 - optionsCount / 2 + 2);
        for (int i = 0; i < options.Count; i++)
        {
            bool isSelected = i == _selected;
            Console.WriteLine(
                SnakeGame.Center( // TODO: move selected pre- and suffix into own method
                    $"{(isSelected ? "> " : "")}{options[i].Text}{(isSelected ? " <" : "")}"
                )
            );
        }
    }

    protected override Screen? Handle(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                _selected = (_selected + options.Count - 1) % options.Count;
                refresh = true;
                break;
            case ConsoleKey.DownArrow:
                _selected = (_selected + options.Count + 1) % options.Count;
                refresh = true;
                break;
            case ConsoleKey.Enter:
                return options[_selected].Next();
        }
        return this;
    }
}

class GameScreen(GameSettings settings) : Screen
{
    enum Heading
    {
        Up,
        Left,
        Down,
        Right,
    }

    record struct Position(int X, int Y);

    static readonly Color EmptyColor = Color.FromArgb(60, 180, 60);
    static readonly Color SnakeBodyColor = Color.FromArgb(50, 140, 210);
    static readonly Color SnakeHeadColor = Color.FromArgb(50, 120, 180);
    static readonly Color AppleColor = Color.FromArgb(150, 50, 50);

    static readonly int[] hx = [0, -1, 0, 1];
    static readonly int[] hy = [-1, 0, 1, 0];

    readonly GameSettings Settings = settings with { }; // use a copy of settings so setting changes dont leak into paused games
    readonly Queue<Position> Snake = new([new(settings.BoardSize / 2, settings.BoardSize / 2)]);
    Position? Apple;
    Heading heading;
    Heading newHeading; // TODO: pretty way to do this?
    bool paused = false;
    public int score = 0;
    int tick = 0;

    protected override Screen? Update()
    {
        if (!paused)
        {
            if (tick >= Settings.TickSpeed / 10)
            {
                heading = newHeading;

                if (!TryMoveSnake())
                    return new GameOverScreen(score);

                EnsureApple();

                DrawStatus();

                tick = 0;
            }
            else
            {
                tick++;
            }
        }

        return this;
    }

    bool TryMoveSnake()
    {
        Position prevHead = Snake.Last();
        DrawPixel(prevHead, SnakeBodyColor);

        Position newHead = prevHead;
        newHead.X += hx[(int)heading];
        newHead.Y += hy[(int)heading];

        // TODO: make collision with the board boundries a optional lose condition
        newHead.X = Wrap(newHead.X);
        newHead.Y = Wrap(newHead.Y);

        if (Apple == newHead)
            score++;

        while (Snake.Count >= (score + Settings.InitialSnakeLength))
        {
            Position prevTail = Snake.Dequeue();
            DrawPixel(prevTail, EmptyColor);
        }

        if (Snake.Contains(newHead))
            return false;

        Snake.Enqueue(newHead);
        DrawPixel(newHead, SnakeHeadColor);

        return true;
    }

    void EnsureApple()
    {
        if (Apple is { } current && !Snake.Contains(current))
            return;

        Position apple;
        do
        {
            apple = new(
                Random.Shared.Next(Settings.BoardSize),
                Random.Shared.Next(Settings.BoardSize)
            );
        } while (Snake.Contains(apple));

        Apple = apple;
        DrawPixel(apple, AppleColor);
    }

    int Wrap(int pos) =>
        pos >= Settings.BoardSize ? 0
        : 0 > pos ? Settings.BoardSize - 1
        : pos;

    protected override Screen? Handle(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                if (heading != Heading.Down)
                    newHeading = Heading.Up;
                break;
            case ConsoleKey.LeftArrow:
                if (heading != Heading.Right)
                    newHeading = Heading.Left;
                break;
            case ConsoleKey.DownArrow:
                if (heading != Heading.Up)
                    newHeading = Heading.Down;
                break;
            case ConsoleKey.RightArrow:
                if (heading != Heading.Left)
                    newHeading = Heading.Right;
                break;
            case ConsoleKey.Spacebar:
                // TODO: fix should only lose one score when toggeling paused off at most one per tick
                if (score > 0)
                    score--;
                paused = !paused;
                break;
            case ConsoleKey.Escape:
                return new Menu(this);
        }
        return this;
    }

    protected override void Draw()
    {
        for (int i = 0; i < Settings.BoardSize; i++)
        {
            for (int j = 0; j < Settings.BoardSize; j++)
            {
                DrawPixel(new(j, i), EmptyColor);
            }
        }

        foreach (Position pos in Snake)
        {
            DrawPixel(pos, pos == Snake.Last() ? SnakeHeadColor : SnakeBodyColor);
        }

        if (Apple is not null)
            DrawPixel(Apple.Value, AppleColor);

        DrawStatus();
    }

    void DrawStatus()
    {
        // TODO: redo this
        Console.SetCursorPosition(0, Console.WindowHeight / 2 + Settings.BoardSize / 2);
        string text =
            $"Score: {score} - Length: {score + Settings.InitialSnakeLength}{(paused ? " - Paused" : "")}";
        Console.Write(SnakeGame.Center(text));
    }

    void DrawPixel(Position position, Color color)
    {
        Console.SetCursorPosition(
            Console.WindowWidth / 2 - Settings.BoardSize + position.X * 2,
            Console.WindowHeight / 2 - Settings.BoardSize / 2 + position.Y
        );
        Console.Write($"\x1b[48;2;{color.R};{color.G};{color.B}m  \x1b[0m");
    }
}
