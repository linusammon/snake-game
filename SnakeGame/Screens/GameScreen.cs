using System.Diagnostics;
using SnakeGame.Game;
using SnakeGame.Storage;
using SnakeGame.Terminal;

namespace SnakeGame.Screens;

class GameScreen(Round? round) : Screen
{
    public override Size MinSize =>
        new(Math.Max(_round.BoardSize * 2, 40), _round.BoardSize + 3 + _round.BoardSize % 2);

    protected override string? Hints => "[Arrows] Move | [Space] Pause | [Esc] Menu";

    readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    readonly Round _round = round is not null ? round : new();

    protected override void Draw()
    {
        Dictionary<Position, Cell> cells = _round.GetCells();
        Renderer.UpdateCells(cells, _round.BoardSize);
        Renderer.DrawStatus(_round.Score, _round.IsPaused, _round.BoardSize);
    }

    protected override Screen? Update()
    {
        if (!_round.IsPaused && _stopwatch.ElapsedMilliseconds >= _round.TickIntervalMs)
        {
            _stopwatch.Restart();

            Dictionary<Position, Cell>? changes = _round.Tick();

            if (changes is null)
            {
                int highscore = JsonStore.Load<int>(JsonStore.HighScoreFile, 0);
                if (_round.Score > highscore)
                    JsonStore.Save<int>(JsonStore.HighScoreFile, _round.Score);

                return new GameOverMenuScreen(_round.Score);
            }

            Renderer.UpdateCells(changes, _round.BoardSize);
            Renderer.DrawStatus(_round.Score, _round.IsPaused, _round.BoardSize);
        }

        return this;
    }

    protected override Screen? Handle(ConsoleKey key)
    {
        if (ToDirection(key) is Direction direction)
        {
            _round.Turn(direction);
            return this;
        }

        switch (key)
        {
            case ConsoleKey.Spacebar:
                _round.TogglePause();
                _stopwatch.Restart();
                Renderer.DrawStatus(_round.Score, _round.IsPaused, _round.BoardSize);
                break;
            case ConsoleKey.Escape:
                Save(_round);
                return new MainMenuScreen();
        }

        return this;
    }

    static Direction? ToDirection(ConsoleKey key) =>
        key switch
        {
            ConsoleKey.UpArrow or ConsoleKey.W => Direction.Up,
            ConsoleKey.LeftArrow or ConsoleKey.A => Direction.Left,
            ConsoleKey.DownArrow or ConsoleKey.S => Direction.Down,
            ConsoleKey.RightArrow or ConsoleKey.D => Direction.Right,
            _ => null,
        };

    static void Save(Round round)
    {
        LinkedList<RoundSave> saves = JsonStore.Load<LinkedList<RoundSave>>(
            JsonStore.SavesFile,
            []
        );

        saves.AddFirst(round.ToSave());

        if (saves.Count > 10)
            saves.RemoveLast();

        JsonStore.Save(JsonStore.SavesFile, saves);
    }
}
