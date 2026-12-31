namespace SnakeGame;

using System.Diagnostics;
using System.Drawing;

public static class GameSettings
{
    public static int BoardSize { get; set; } = 20;
    public static int TickIntervalMs { get; set; } = 200;
    public static int StartLength { get; set; } = 3;
    public static int MaxApples { get; set; } = 1;
    public static bool WrapAround { get; set; } = true;
}

class SnakeGame
{
    static async Task Main(string[] args)
    {
        Console.CursorVisible = false;

        Screen? current = new Menu(null);

        while (true)
        {
            current = await current.Run();
            if (current is null)
                return;
        }
    }

    // TODO: extract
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

// TODO: extract nearly identical menu logic into its own abstract MenuScreen class
class Menu(Game? game) : Screen
{
    record Option(string Text, Func<bool> IsVisible, Func<Screen?> Next);

    readonly List<Option> _options =
    [
        new("New Game", () => true, () => new GameScreen(null)),
        new("Resume Game", () => game is not null, () => new GameScreen(game)),
        new("Settings", () => true, () => new SettingsScreen(game)),
    ];

    // TODO: dont build a new list everytime this gets called
    List<Option> VisibleOptions => [.. _options.Where(option => option.IsVisible())];

    int _selected = 0;

    // TODO: refactor line nr magic

    protected override void Draw()
    {
        Console.SetCursorPosition(0, Console.WindowHeight / 2 - VisibleOptions.Count / 2 - 2); // TODO: Extract into helper function that vertically centers the cursor with a given offset
        Console.WriteLine(SnakeGame.Center("SNAKE GAME"));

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

// TODO: extract nearly identical menu logic into its own abstract MenuScreen class
class SettingsScreen(Game? game) : Screen
{
    record Option(string Text, Func<string> Value, Action Increment, Action Decrement);

    readonly List<Option> _options =
    [
        new(
            "Board Size",
            () => GameSettings.BoardSize.ToString(),
            () => GameSettings.BoardSize++,
            () =>
            {
                int newBoardSize = Math.Max(GameSettings.BoardSize - 1, 5);
                int positions = newBoardSize * newBoardSize;
                if (GameSettings.MaxApples + GameSettings.StartLength <= positions)
                    GameSettings.BoardSize = newBoardSize;
            }
        ),
        new(
            "Move Delay in ms",
            () => GameSettings.TickIntervalMs.ToString(),
            () => GameSettings.TickIntervalMs += 10,
            () => GameSettings.TickIntervalMs = Math.Max(GameSettings.TickIntervalMs - 10, 10)
        ),
        new(
            "Starting Length",
            () => GameSettings.StartLength.ToString(),
            () =>
            {
                int newInitialSnakeLength = GameSettings.StartLength + 1;
                int positions = GameSettings.BoardSize * GameSettings.BoardSize;
                if (newInitialSnakeLength + GameSettings.MaxApples <= positions)
                    GameSettings.StartLength = newInitialSnakeLength;
            },
            () => GameSettings.StartLength = Math.Max(GameSettings.StartLength - 1, 1)
        ),
        new(
            "Max Apples",
            () => GameSettings.MaxApples.ToString(),
            () =>
            {
                int newApples = GameSettings.MaxApples + 1;
                int positions = GameSettings.BoardSize * GameSettings.BoardSize;
                if (newApples + GameSettings.StartLength <= positions)
                    GameSettings.MaxApples = newApples;
            },
            () => GameSettings.MaxApples = Math.Max(GameSettings.MaxApples - 1, 1)
        ),
        new(
            "Wrap around the board",
            () => GameSettings.WrapAround.ToString(),
            () => GameSettings.WrapAround = !GameSettings.WrapAround,
            () => GameSettings.WrapAround = !GameSettings.WrapAround
        ),
    ];

    int _selected = 0;

    // TODO: refactor line nr magic

    protected override void Draw()
    {
        Console.SetCursorPosition(0, Console.WindowHeight / 2 - 3 - _options.Count); // TODO: Extract into helper function that vertically centers the cursor with a given offset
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

            Console.SetCursorPosition(0, row += 3); // TODO: Extract into helper function that vertically centers the cursor with a given offset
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
                return new Menu(game);
        }

        return this;
    }
}

// TODO: extract nearly identical menu logic into its own abstract MenuScreen class
class GameOverScreen(int score) : Screen
{
    record Option(string Text, Func<Screen?> Next);

    readonly List<Option> _options =
    [
        new("Play Again", () => new GameScreen(null)),
        new("Main Menu", () => new Menu(null)),
    ];

    int _selected = 0;

    // TODO: refactor line nr magic

    protected override void Draw()
    {
        int row = Console.WindowHeight / 2 - 2 - _options.Count / 2; // TODO: Extract into helper function that vertically centers the cursor with a given offset

        Console.SetCursorPosition(0, row);
        Console.Write(SnakeGame.Center("GAME OVER!"));
        Console.SetCursorPosition(0, row += 2);
        Console.WriteLine(SnakeGame.Center($"Score: {score}"));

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

record struct Position(int X, int Y);

enum Heading
{
    Up,
    Left,
    Down,
    Right,
}

class GameScreen(Game? game) : Screen
{
    readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    readonly Game _game = game is not null ? game : new();

    protected override void Draw()
    {
        Dictionary<Position, PixelType> pixels = _game.GetPixels();
        GameRenderer.UpdatePixels(pixels, _game.BoardSize);
        GameRenderer.DrawStatus(_game.Score, _game.IsPaused, _game.BoardSize);
    }

    protected override Screen? Update()
    {
        if (!_game.IsPaused && _stopwatch.ElapsedMilliseconds >= _game.TickIntervalMs)
        {
            _stopwatch.Restart();

            Dictionary<Position, PixelType>? changes = _game.Tick();

            if (changes is null)
                return new GameOverScreen(_game.Score);

            GameRenderer.UpdatePixels(changes, _game.BoardSize);
            GameRenderer.DrawStatus(_game.Score, _game.IsPaused, _game.BoardSize);
        }

        return this;
    }

    protected override Screen? Handle(ConsoleKey key)
    {
        if (ToHeading(key) is Heading heading)
        {
            _game.Turn(heading);
            return this;
        }

        switch (key)
        {
            case ConsoleKey.Spacebar:
                _game.TogglePause();
                _stopwatch.Restart();
                GameRenderer.DrawStatus(_game.Score, _game.IsPaused, _game.BoardSize);
                break;
            case ConsoleKey.Escape:
                return new Menu(_game);
        }

        return this;
    }

    static Heading? ToHeading(ConsoleKey key) =>
        key switch
        {
            ConsoleKey.UpArrow or ConsoleKey.W => Heading.Up,
            ConsoleKey.LeftArrow or ConsoleKey.A => Heading.Left,
            ConsoleKey.DownArrow or ConsoleKey.S => Heading.Down,
            ConsoleKey.RightArrow or ConsoleKey.D => Heading.Right,
            _ => null,
        };
}

enum PixelType
{
    Empty,
    Body,
    Head,
    Apple,
}

class Game()
{
    static readonly int[] OffsetX = [0, -1, 0, 1];
    static readonly int[] OffsetY = [-1, 0, 1, 0];

    public bool IsPaused { get; private set; } = false;
    public int Score { get; private set; } = 0;
    public int BoardSize { get; } = GameSettings.BoardSize;
    public int TickIntervalMs { get; } = GameSettings.TickIntervalMs;

    readonly int _startLength = GameSettings.StartLength;
    readonly int _maxApples = GameSettings.MaxApples;
    readonly bool _wrapAround = GameSettings.WrapAround;

    readonly Queue<Position> _snake = new([
        new(GameSettings.BoardSize / 2, GameSettings.BoardSize / 2),
    ]);
    readonly HashSet<Position> _apples = [];

    Heading _heading;
    Heading _nextHeading;
    bool _penalized = false;

    public Dictionary<Position, PixelType>? Tick()
    {
        if (_penalized)
        {
            _penalized = false;
            if (Score > 0)
                Score--;
        }

        _heading = _nextHeading;

        Dictionary<Position, PixelType> changes = [];

        if (!TryMoveSnake(changes))
            return null;

        while (_apples.Count < Math.Min(_maxApples, BoardSize * BoardSize - _snake.Count))
            SpawnApple(changes);

        return changes;
    }

    public void Turn(Heading heading)
    {
        if (heading != Opposite(_heading))
            _nextHeading = heading;
    }

    public void TogglePause()
    {
        IsPaused = !IsPaused;
        _penalized = true;
    }

    public Dictionary<Position, PixelType> GetPixels()
    {
        Dictionary<Position, PixelType> pixels = [];

        for (int i = 0; i < BoardSize; i++)
        {
            for (int j = 0; j < BoardSize; j++)
            {
                pixels[new(i, j)] = PixelType.Empty;
            }
        }

        Position head = _snake.Last();
        foreach (Position pos in _snake)
            pixels[pos] = pos == head ? PixelType.Head : PixelType.Body;

        foreach (Position pos in _apples)
            pixels[pos] = PixelType.Apple;

        return pixels;
    }

    bool TryMoveSnake(Dictionary<Position, PixelType> changes)
    {
        Position prevHead = _snake.Last();
        changes[prevHead] = PixelType.Body;

        Position newHead = new(
            prevHead.X + OffsetX[(int)_heading],
            prevHead.Y + OffsetY[(int)_heading]
        );

        if (!TryResolvePosition(newHead, out newHead))
            return false;

        if (_apples.Remove(newHead))
            Score++;

        while (_snake.Count >= (Score + _startLength))
        {
            Position prevTail = _snake.Dequeue();
            changes[prevTail] = PixelType.Empty;
        }

        if (_snake.Contains(newHead))
            return false;

        _snake.Enqueue(newHead);
        changes[newHead] = PixelType.Head;

        return true;
    }

    bool TryResolvePosition(Position pos, out Position result)
    {
        result = pos;

        if (IsInBounds(pos.X) && IsInBounds(pos.Y))
            return true;

        if (!_wrapAround)
            return false;

        result = new Position(WrapCoordinate(pos.X), WrapCoordinate(pos.Y));
        return true;
    }

    bool IsInBounds(int i) => i >= 0 && i < BoardSize;

    int WrapCoordinate(int i) =>
        i < 0 ? BoardSize - 1
        : i >= BoardSize ? 0
        : i;

    void SpawnApple(Dictionary<Position, PixelType> changes)
    {
        int[] occupied = [.. _snake.Select(ToPixelIndex), .. _apples.Select(ToPixelIndex)];

        int unoccupied = BoardSize * BoardSize - occupied.Length;

        if (unoccupied == 0)
            return;

        int f = Random.Shared.Next(unoccupied);

        Array.Sort(occupied);

        foreach (int o in occupied)
        {
            if (o <= f)
                f++;
            else
                break;
        }

        Position apple = new(f % BoardSize, f / BoardSize);

        _apples.Add(apple);
        changes[apple] = PixelType.Apple;
    }

    int ToPixelIndex(Position p) => p.Y * BoardSize + p.X;

    static Heading Opposite(Heading heading) =>
        heading switch
        {
            Heading.Up => Heading.Down,
            Heading.Left => Heading.Right,
            Heading.Down => Heading.Up,
            Heading.Right => Heading.Left,
            _ => throw new ArgumentOutOfRangeException(),
        };
}

static class GameRenderer
{
    public static void DrawStatus(int score, bool isPaused, int boardSize)
    {
        Console.SetCursorPosition(0, Console.WindowHeight / 2 + (boardSize + 1) / 2);
        Console.Write(SnakeGame.Center($"Score: {score}{(isPaused ? " - Paused" : "")}"));
    }

    public static void UpdatePixels(Dictionary<Position, PixelType> pixels, int boardSize)
    {
        foreach (KeyValuePair<Position, PixelType> pixel in pixels)
            DrawPixel(pixel.Key, pixel.Value, boardSize);
    }

    static void DrawPixel(Position position, PixelType type, int boardSize)
    {
        Color color = GetColorFromType(type);

        Console.SetCursorPosition(
            Console.WindowWidth / 2 - boardSize + position.X * 2,
            Console.WindowHeight / 2 - boardSize / 2 + position.Y
        );

        Console.Write($"\x1b[48;2;{color.R};{color.G};{color.B}m  \x1b[0m");
    }

    static Color GetColorFromType(PixelType type) =>
        type switch
        {
            PixelType.Empty => Color.FromArgb(60, 180, 60),
            PixelType.Body => Color.FromArgb(50, 140, 210),
            PixelType.Head => Color.FromArgb(50, 120, 180),
            PixelType.Apple => Color.FromArgb(150, 50, 50),
            _ => throw new ArgumentOutOfRangeException(),
        };
}
