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
    static async Task Main(string[] args)
    {
        Console.CursorVisible = false;

        Screen? current = new Menu(new(20, 200, 3), null);

        while (true)
        {
            current = await current.Run();
            if (current is null)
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

class Menu(GameSettings settings, GameScreen? game) : Screen
{
    record Option(string Text, Func<bool> IsVisible, Func<Screen?> Next);

    readonly List<Option> _options =
    [
        new("New Game", () => true, () => new GameScreen(settings)),
        new("Resume Game", () => game is not null, () => game),
        new("Settings", () => true, () => new SettingsScreen(settings, game)),
    ];

    List<Option> VisibleOptions => [.. _options.Where(option => option.IsVisible())];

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

class SettingsScreen(GameSettings settings, GameScreen? game) : Screen
{
    record Option(string Text, Func<string> Value, Action Increment, Action Decrement);

    readonly List<Option> _options =
    [
        new(
            "Game Size",
            () => settings.BoardSize.ToString(),
            () => settings.BoardSize++,
            () => settings.BoardSize = Math.Max(--settings.BoardSize, 5)
        ),
        new(
            "Game Tick Speed (ms)",
            () => settings.TickSpeed.ToString(),
            () => settings.TickSpeed += 10,
            () => settings.TickSpeed = Math.Max(settings.TickSpeed -= 10, 10)
        ),
        new(
            "Initial Snake Length",
            () => settings.InitialSnakeLength.ToString(),
            () => settings.InitialSnakeLength++,
            () => settings.InitialSnakeLength = Math.Max(--settings.InitialSnakeLength, 1)
        ),
    ];

    int _selected = 0;

    // TODO: refactor line nr magic

    protected override void Draw()
    {
        Console.SetCursorPosition(0, Console.WindowHeight / 2 - 3 - _options.Count);
        Console.WriteLine(SnakeGame.Center("SETTINGS"));

        Refresh();
    }

    protected override void Refresh()
    {
        _selected = Math.Clamp(_selected, 0, _options.Count - 1);

        int row = Console.WindowHeight / 2 - _options.Count - 3;

        for (int i = 0; i < _options.Count; i++)
        {
            bool isSelected = i == _selected;

            Console.SetCursorPosition(0, row += 3);
            Console.WriteLine( // TODO: move selected pre- and suffix into own method
                SnakeGame.Center(
                    $"{(isSelected ? "> " : "")}{_options[i].Text}{(isSelected ? " <" : "")}"
                )
            );
            Console.WriteLine(SnakeGame.Center(_options[i].Value()));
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
                return new Menu(settings, game);
        }

        return this;
    }
}

class GameOverScreen(GameSettings settings, int score) : Screen
{
    record Option(string Text, Func<Screen?> Next);

    readonly List<Option> _options =
    [
        new("Play Again", () => new GameScreen(settings)),
        new("Main Menu", () => new Menu(settings, null)),
    ];

    int _selected = 0;

    // TODO: refactor line nr magic

    protected override void Draw()
    {
        int row = Console.WindowHeight / 2 - 2 - _options.Count / 2;

        Console.SetCursorPosition(0, row);
        Console.Write(SnakeGame.Center("GAME OVER!"));
        Console.SetCursorPosition(0, row += 2);
        Console.WriteLine(SnakeGame.Center($"Score: {score}"));

        Refresh();
    }

    protected override void Refresh()
    {
        _selected = Math.Clamp(_selected, 0, _options.Count - 1);

        Console.SetCursorPosition(0, Console.WindowHeight / 2 - _options.Count / 2 + 2);
        for (int i = 0; i < _options.Count; i++)
        {
            bool isSelected = i == _selected;
            Console.WriteLine(
                SnakeGame.Center( // TODO: move selected pre- and suffix into own method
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

    static readonly int[] DeltaX = [0, -1, 0, 1];
    static readonly int[] DeltaY = [-1, 0, 1, 0];

    readonly GameSettings _snapshot = settings with { }; // use a copy of settings so setting changes dont spill into _isPaused games
    readonly Queue<Position> _snake = new([new(settings.BoardSize / 2, settings.BoardSize / 2)]);
    Position? _apple;
    Heading _heading;
    Heading _nextHeading; // TODO: pretty way to do this?
    bool _isPaused = false;
    int _score = 0;
    int _tick = 0;

    protected override Screen? Update()
    {
        if (!_isPaused)
        {
            if (_tick >= _snapshot.TickSpeed / 10)
            {
                _heading = _nextHeading;

                if (!TryMoveSnake())
                    return new GameOverScreen(settings, _score);

                EnsureApple();

                DrawStatus();

                _tick = 0;
            }
            else
            {
                _tick++;
            }
        }

        return this;
    }

    bool TryMoveSnake()
    {
        Position prevHead = _snake.Last();
        DrawPixel(prevHead, SnakeBodyColor);

        Position newHead = prevHead;
        newHead.X += DeltaX[(int)_heading];
        newHead.Y += DeltaY[(int)_heading];

        // TODO: make collision with the board boundries a optional lose condition
        newHead.X = Wrap(newHead.X);
        newHead.Y = Wrap(newHead.Y);

        if (_apple == newHead)
            _score++;

        while (_snake.Count >= (_score + _snapshot.InitialSnakeLength))
        {
            Position prevTail = _snake.Dequeue();
            DrawPixel(prevTail, EmptyColor);
        }

        if (_snake.Contains(newHead))
            return false;

        _snake.Enqueue(newHead);
        DrawPixel(newHead, SnakeHeadColor);

        return true;
    }

    void EnsureApple()
    {
        if (_apple is { } current && !_snake.Contains(current))
            return;

        Position apple;
        do
        {
            apple = new(
                Random.Shared.Next(_snapshot.BoardSize),
                Random.Shared.Next(_snapshot.BoardSize)
            );
        } while (_snake.Contains(apple));

        _apple = apple;
        DrawPixel(apple, AppleColor);
    }

    int Wrap(int pos) =>
        pos >= _snapshot.BoardSize ? 0
        : 0 > pos ? _snapshot.BoardSize - 1
        : pos;

    protected override Screen? Handle(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                if (_heading != Heading.Down)
                    _nextHeading = Heading.Up;
                break;
            case ConsoleKey.LeftArrow:
                if (_heading != Heading.Right)
                    _nextHeading = Heading.Left;
                break;
            case ConsoleKey.DownArrow:
                if (_heading != Heading.Up)
                    _nextHeading = Heading.Down;
                break;
            case ConsoleKey.RightArrow:
                if (_heading != Heading.Left)
                    _nextHeading = Heading.Right;
                break;
            case ConsoleKey.Spacebar:
                // TODO: fix should only lose one score when toggeling paused off at most one per tick
                if (_score > 0)
                    _score--;
                _isPaused = !_isPaused;
                break;
            case ConsoleKey.Escape:
                return new Menu(settings, this);
        }
        return this;
    }

    protected override void Draw()
    {
        for (int i = 0; i < _snapshot.BoardSize; i++)
        {
            for (int j = 0; j < _snapshot.BoardSize; j++)
            {
                DrawPixel(new(j, i), EmptyColor);
            }
        }

        foreach (Position pos in _snake)
        {
            DrawPixel(pos, pos == _snake.Last() ? SnakeHeadColor : SnakeBodyColor);
        }

        if (_apple is not null)
            DrawPixel(_apple.Value, AppleColor);

        DrawStatus();
    }

    void DrawStatus()
    {
        // TODO: redo this
        Console.SetCursorPosition(0, Console.WindowHeight / 2 + _snapshot.BoardSize / 2);
        string text =
            $"Score: {_score} - Length: {_score + _snapshot.InitialSnakeLength}{(_isPaused ? " - Paused" : "")}";
        Console.Write(SnakeGame.Center(text));
    }

    void DrawPixel(Position position, Color color)
    {
        Console.SetCursorPosition(
            Console.WindowWidth / 2 - _snapshot.BoardSize + position.X * 2,
            Console.WindowHeight / 2 - _snapshot.BoardSize / 2 + position.Y
        );
        Console.Write($"\x1b[48;2;{color.R};{color.G};{color.B}m  \x1b[0m");
    }
}
