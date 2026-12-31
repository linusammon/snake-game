namespace SnakeGame.Game;

public static class Settings
{
    public static int BoardSize { get; set; } = 20;
    public static int TickIntervalMs { get; set; } = 200;
    public static int StartLength { get; set; } = 3;
    public static int MaxApples { get; set; } = 1;
    public static bool WrapAround { get; set; } = true;
}
