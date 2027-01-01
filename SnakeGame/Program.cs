using SnakeGame.Game;
using SnakeGame.Screens;
using SnakeGame.Storage;

namespace SnakeGame;

class Program
{
    static async Task Main(string[] args)
    {
        Console.CursorVisible = false;

        Settings.Current = JsonStore.Load<Settings>(JsonStore.SettingsFile, Settings.Current);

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
