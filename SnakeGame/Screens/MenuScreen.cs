using SnakeGame.Terminal;

namespace SnakeGame.Screens;

abstract class MenuScreen : Screen
{
    public override Size MinSize => new(45, Header.Length + BuildLines().Length + 2);

    int _selected = 0;

    protected abstract string[] Header { get; }
    protected abstract List<MenuItem> Items { get; }

    protected virtual Screen? Back() => this;

    protected override void Draw()
    {
        Text.WriteLines(-(BuildLines().Length + Header.Length) / 2 - 1, Header);
        Refresh();
    }

    void Refresh()
    {
        string[] lines = BuildLines();
        Text.WriteLines(-(Header.Length + lines.Length) / 2 + Header.Length, lines);
    }

    protected override Screen? Handle(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                Move(-1);
                break;
            case ConsoleKey.DownArrow:
                Move(1);
                break;
            case ConsoleKey.LeftArrow:
                Change(-1);
                break;
            case ConsoleKey.RightArrow:
                Change(1);
                break;
            case ConsoleKey.Enter:
                return Items[_selected].Select?.Invoke() ?? this;
            case ConsoleKey.Escape:
                return Back();
        }

        return this;
    }

    void Move(int step)
    {
        int count = Items.Count;
        _selected = (count + _selected + step) % count;
        Refresh();
    }

    void Change(int step)
    {
        Items[_selected].Change?.Invoke(step);
        Refresh();
    }

    string[] BuildLines() => [.. Items.SelectMany(ItemLines)];

    string[] ItemLines(MenuItem item, int i)
    {
        string label = i == _selected ? $"> {item.Label} <" : item.Label;

        return item.Value() is string value ? [label, value, ""] : [label];
    }
}
