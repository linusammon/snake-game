namespace SnakeGame.Screens;

record struct Size(int Width, int Height)
{
    public readonly bool IsSmallerThan(Size other) => other.Width > Width || other.Height > Height;

    public static Size Get() => new(Console.WindowWidth, Console.WindowHeight);
}
