namespace SnakeGame;

using Screens;

class Program
{
    static async Task Main(string[] args)
    {
        Console.CursorVisible = false;

        Screen? current = new MainMenu(null);

        while (true)
        {
            current = await current.Run();
            if (current is null)
                return;
        }
    }

    // TODO: extract
    public static string Center(string text)
    {
        return text.PadLeft(Console.WindowWidth / 2 + text.Length / 2)
            .PadRight(Console.WindowWidth);
    }
}
