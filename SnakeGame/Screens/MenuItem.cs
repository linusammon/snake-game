namespace SnakeGame.Screens;

record MenuItem(string Label)
{
    public Func<string?> Value { get; init; } = () => null;
    public Func<Screen?>? Select { get; init; }
    public Action<int>? Change { get; init; }
}
