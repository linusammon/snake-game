namespace SnakeGame.Game;

enum Direction
{
    Up,
    Left,
    Down,
    Right,
}

static class DirectionExtensions
{
    public static Direction Opposite(this Direction direction) =>
        direction switch
        {
            Direction.Up => Direction.Down,
            Direction.Left => Direction.Right,
            Direction.Down => Direction.Up,
            Direction.Right => Direction.Left,
            _ => throw new ArgumentOutOfRangeException(nameof(direction)),
        };
}
