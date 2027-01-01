namespace SnakeGame.Game;

class Round
{
    static readonly int[] OffsetX = [0, -1, 0, 1];
    static readonly int[] OffsetY = [-1, 0, 1, 0];

    public bool IsPaused { get; private set; } = false;
    public int Score { get; private set; } = 0;
    public int BoardSize => _settings.BoardSize;
    public int TickIntervalMs => _settings.TickIntervalMs;

    readonly Settings _settings;
    readonly Queue<Position> _snake;
    readonly HashSet<Position> _apples;

    Direction _direction;
    Direction _nextDirection;
    bool _penalized = false;

    public Round()
    {
        _settings = Settings.Current with { };
        _snake = new([new(BoardSize / 2, BoardSize / 2)]);
        _apples = [];
    }

    public Round(RoundSave save)
    {
        _settings = save.Settings;
        Score = save.Score;
        IsPaused = save.IsPaused;
        _penalized = save.Penalized;
        _direction = save.Direction;
        _nextDirection = save.NextDirection;
        _snake = new(save.Snake);
        _apples = [.. save.Apples];
    }

    public RoundSave ToSave() =>
        new(
            _settings,
            Score,
            IsPaused,
            _penalized,
            _direction,
            _nextDirection,
            [.. _snake],
            [.. _apples],
            DateTime.Now
        );

    public Dictionary<Position, Cell>? Tick()
    {
        if (_penalized)
        {
            _penalized = false;
            if (Score > 0)
                Score--;
        }

        _direction = _nextDirection;

        Dictionary<Position, Cell> changes = [];

        if (!TryMoveSnake(changes))
            return null;

        while (_apples.Count < Math.Min(_settings.MaxApples, BoardSize * BoardSize - _snake.Count))
            SpawnApple(changes);

        return changes;
    }

    public void Turn(Direction direction)
    {
        if (direction != _direction.Opposite())
            _nextDirection = direction;
    }

    public void TogglePause()
    {
        IsPaused = !IsPaused;
        _penalized = true;
    }

    public Dictionary<Position, Cell> GetCells()
    {
        Dictionary<Position, Cell> cells = [];

        for (int i = 0; i < BoardSize; i++)
        {
            for (int j = 0; j < BoardSize; j++)
            {
                cells[new(i, j)] = Cell.Empty;
            }
        }

        Position head = _snake.Last();
        foreach (Position pos in _snake)
            cells[pos] = pos == head ? Cell.Head : Cell.Body;

        foreach (Position pos in _apples)
            cells[pos] = Cell.Apple;

        return cells;
    }

    bool TryMoveSnake(Dictionary<Position, Cell> changes)
    {
        Position prevHead = _snake.Last();
        changes[prevHead] = Cell.Body;

        Position newHead = new(
            prevHead.X + OffsetX[(int)_direction],
            prevHead.Y + OffsetY[(int)_direction]
        );

        if (!TryResolvePosition(newHead, out newHead))
            return false;

        if (_apples.Remove(newHead))
            Score++;

        while (_snake.Count >= (Score + _settings.StartLength))
        {
            Position prevTail = _snake.Dequeue();
            changes[prevTail] = Cell.Empty;
        }

        if (_snake.Contains(newHead))
            return false;

        _snake.Enqueue(newHead);
        changes[newHead] = Cell.Head;

        return true;
    }

    bool TryResolvePosition(Position pos, out Position result)
    {
        result = pos;

        if (IsInBounds(pos.X) && IsInBounds(pos.Y))
            return true;

        if (!_settings.WrapAround)
            return false;

        result = new Position(WrapCoordinate(pos.X), WrapCoordinate(pos.Y));
        return true;
    }

    bool IsInBounds(int i) => i >= 0 && i < BoardSize;

    int WrapCoordinate(int i) =>
        i < 0 ? BoardSize - 1
        : i >= BoardSize ? 0
        : i;

    void SpawnApple(Dictionary<Position, Cell> changes)
    {
        int[] occupied =
        [
            .. _snake.Select(p => p.ToIndex(BoardSize)),
            .. _apples.Select(p => p.ToIndex(BoardSize)),
        ];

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

        Position apple = Position.FromIndex(f, BoardSize);

        _apples.Add(apple);
        changes[apple] = Cell.Apple;
    }
}
