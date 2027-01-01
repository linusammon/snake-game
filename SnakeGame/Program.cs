
using SnakeGame.Screens;

namespace SnakeGame;
class Program
{
    static async Task Main(string[] args)
    {
        Console.CursorVisible = false;

        Screen? current = new MainMenuScreen(null);

        while (true)
        {
            current = await current.Run();
            if (current is null)
            {
                Console.Clear();
                Console.CursorVisible = true;
                return;
            }
        }
    }
}
