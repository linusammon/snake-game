namespace SnakeGame;

using System.Diagnostics;
using System.Drawing;

public record GameSettings
{
    public int BoardSize { get; set; }
    public int TickSpeed { get; set; }
    public int InitialSnakeLength { get; set; }
    public int Apples { get; set; }

    public GameSettings(int boardSize, int tickSpeed, int initialSnakeLength, int apples)
    {
        BoardSize = boardSize;
        TickSpeed = tickSpeed;
        InitialSnakeLength = initialSnakeLength;
        Apples = apples;
    }
}

class SnakeGame
{
    static async Task Main(string[] args)
    {
        Console.CursorVisible = false;

        Screen? current = new Menu(new(20, 200, 3, 1), null);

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
class Menu(GameSettings settings, GameScreen? game) : Screen
{
    record Option(string Text, Func<bool> IsVisible, Func<Screen?> Next);

    readonly List<Option> _options =
    [
        new("New Game", () => true, () => new GameScreen(settings)),
        new("Resume Game", () => game is not null, () => game),
        new("Settings", () => true, () => new SettingsScreen(settings, game)),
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
class SettingsScreen(GameSettings settings, GameScreen? game) : Screen
{
    record Option(string Text, Func<string> Value, Action Increment, Action Decrement);

    readonly List<Option> _options =
    [
        new(
            "Game Size",
            () => settings.BoardSize.ToString(),
            () => settings.BoardSize++,
            () =>
            {
                int newBoardSize = Math.Max(settings.BoardSize - 1, 5);
                int positions = newBoardSize * newBoardSize;
                if (settings.Apples + settings.InitialSnakeLength <= positions)
                    settings.BoardSize = newBoardSize;
            }
        ),
        new(
            "Game Tick Speed (ms)",
            () => settings.TickSpeed.ToString(),
            () => settings.TickSpeed += 10,
            () => settings.TickSpeed = Math.Max(settings.TickSpeed - 10, 10)
        ),
        new(
            "Initial Snake Length",
            () => settings.InitialSnakeLength.ToString(),
            () =>
            {
                int newInitialSnakeLength = settings.InitialSnakeLength + 1;
                int positions = settings.BoardSize * settings.BoardSize;
                if (newInitialSnakeLength + settings.Apples <= positions)
                    settings.InitialSnakeLength = newInitialSnakeLength;
            },
            () => settings.InitialSnakeLength = Math.Max(settings.InitialSnakeLength - 1, 1)
        ),
        new(
            "Amount of apples",
            () => settings.Apples.ToString(),
            () =>
            {
                int newApples = settings.Apples + 1;
                int positions = settings.BoardSize * settings.BoardSize;
                if (newApples + settings.InitialSnakeLength <= positions)
                    settings.Apples = newApples;
            },
            () => settings.Apples = Math.Max(settings.Apples - 1, 1)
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
                return new Menu(settings, game);
        }

        return this;
    }
}

// TODO: extract nearly identical menu logic into its own abstract MenuScreen class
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

    // TODO: move game rendering logic into its own class
    static readonly Color EmptyColor = Color.FromArgb(60, 180, 60);
    static readonly Color SnakeBodyColor = Color.FromArgb(50, 140, 210);
    static readonly Color SnakeHeadColor = Color.FromArgb(50, 120, 180);
    static readonly Color AppleColor = Color.FromArgb(150, 50, 50);

    static readonly int[] DeltaX = [0, -1, 0, 1];
    static readonly int[] DeltaY = [-1, 0, 1, 0];

    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

    readonly GameSettings _snapshot = settings with { }; // use a copy of settings so setting changes dont spill into _isPaused games
    readonly Queue<Position> _snake = new([new(settings.BoardSize / 2, settings.BoardSize / 2)]); // TODO: extract into its own snake class
    readonly HashSet<Position> _apples = [];
    Heading _heading;
    Heading _nextHeading; // TODO: pretty way to do this?
    bool _penalized = false;
    int _score = 0;

    protected override Screen? Update()
    {
        if (_stopwatch.IsRunning && _stopwatch.ElapsedMilliseconds >= _snapshot.TickSpeed)
        {
            _stopwatch.Restart();

            if (_penalized)
            {
                _penalized = false;
                if (_score > 0)
                    _score--;
            }

            _heading = _nextHeading;

            if (!TryMoveSnake())
                return new GameOverScreen(settings, _score);

            while (_apples.Count < Math.Min(_snapshot.Apples, _snapshot.BoardSize * _snapshot.BoardSize - _snake.Count))
                SpawnApple();

            DrawStatus();
        }

        return this;
    }

    void SpawnApple()
    {
        // one dimensional array containing every occupied position
        int[] occupied = [.. _snake.Select(Index), .. _apples.Select(Index)];

        // get num of unoccupied positions
        int unoccupied = _snapshot.BoardSize * _snapshot.BoardSize - occupied.Length;

        // return early if no unoccupied positions are left on the board
        if (unoccupied == 0)
            return;

        // gets a random number from 0 to num of unoccupied positions
        int f = Random.Shared.Next(unoccupied);

        // sorted so foreach can go thru it in order
        Array.Sort(occupied);

        // bumps f by one for every occupied position before or equal to it to account for the occupied positions left out when getting the random
        foreach (int o in occupied)
        {
            if (o <= f)
                f++;
            else
                break;
        }

        Position apple = new(f % _snapshot.BoardSize, f / _snapshot.BoardSize);

        _apples.Add(apple);
        DrawPixel(apple, AppleColor);
    }

    int Index(Position p) => p.Y * _snapshot.BoardSize + p.X;

    void TogglePause()
    {
        if (_stopwatch.IsRunning)
            _stopwatch.Stop();
        else
            _stopwatch.Start();
        _penalized = true;
        DrawStatus();
    }

    bool TryMoveSnake() // TODO: extract snake movement logic and collision checks into its ownj snake class
    {
        Position prevHead = _snake.Last();
        DrawPixel(prevHead, SnakeBodyColor);

        Position newHead = prevHead;
        newHead.X += DeltaX[(int)_heading];
        newHead.Y += DeltaY[(int)_heading];

        // TODO: make collision with the board boundries a optional lose condition
        newHead.X = Wrap(newHead.X);
        newHead.Y = Wrap(newHead.Y);

        if (_apples.Remove(newHead))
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

    int Wrap(int pos) => // TODO: make game boundries collision a possible lose condition; probably move this into the snake class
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
                TogglePause();
                break;
            case ConsoleKey.Escape:
                return new Menu(settings, this);
        }
        return this;
    }

    protected override void Draw()
    {
        for (int i = 0; i < _snapshot.BoardSize; i++) // TODO: move into its own DrawBoard method
        {
            for (int j = 0; j < _snapshot.BoardSize; j++)
            {
                DrawPixel(new(j, i), EmptyColor);
            }
        }

        foreach (Position pos in _snake) // TODO: move into snake class
        {
            DrawPixel(pos, pos == _snake.Last() ? SnakeHeadColor : SnakeBodyColor);
        }

        foreach (Position pos in _apples)
            DrawPixel(pos, AppleColor);

        DrawStatus();
    }

    void DrawStatus()
    {
        // TODO: redo this
        Console.SetCursorPosition(0, Console.WindowHeight / 2 + _snapshot.BoardSize / 2 + 1); // TODO: Extract into helper function that vertically centers the cursor with a given offset
        string text = $"Score: {_score}{(!_stopwatch.IsRunning ? " - Paused" : "")}";
        Console.Write(SnakeGame.Center(text));
    }

    // TODO: move game rendering logic into its own class
    void DrawPixel(Position position, Color color)
    {
        Console.SetCursorPosition(
            Console.WindowWidth / 2 - _snapshot.BoardSize + position.X * 2,
            Console.WindowHeight / 2 - _snapshot.BoardSize / 2 + position.Y
        );
        Console.Write($"\x1b[48;2;{color.R};{color.G};{color.B}m  \x1b[0m");
    }
}
