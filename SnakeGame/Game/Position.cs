namespace SnakeGame.Game;

record struct Position(int X, int Y)
{
    public readonly int ToIndex(int boardSize) => Y * boardSize + X;

    public static Position FromIndex(int i, int boardSize) => new(i % boardSize, i / boardSize);
}
