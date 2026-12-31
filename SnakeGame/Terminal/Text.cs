namespace SnakeGame.Terminal;

static class Text
{
    public static void WriteLines(int offset, params string[] lines)
    {
        foreach (string line in lines)
        {
            WriteLine(offset++, line);
        }
    }

    public static void WriteLine(int offset, string line)
    {
        Console.SetCursorPosition(0, Console.WindowHeight / 2 + offset);
        Console.Write(Center(line));
    }

    static string Center(string text)
    {
        int width = Console.WindowWidth;
        return text.PadLeft(width / 2 + text.Length / 2).PadRight(width);
    }
}
