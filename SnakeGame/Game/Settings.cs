namespace SnakeGame.Game;

public record Settings
{
    public static Settings Current { get; set; } = new();

    public int BoardSize { get; set; } = 20;
    public int TickIntervalMs { get; set; } = 200;
    public int StartLength { get; set; } = 3;
    public int MaxApples { get; set; } = 1;
    public bool WrapAround { get; set; } = true;
}
