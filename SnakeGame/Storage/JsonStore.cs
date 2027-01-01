using System.Text.Json;

namespace SnakeGame.Storage;

static class JsonStore
{
    public const string SettingsFile = "settings.json";
    public const string HighScoreFile = "highScore.json";
    public const string SavesFile = "saves.json";

    public static T Load<T>(string file, T fallback)
    {
        if (!File.Exists(file))
            return fallback;

        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(file)) ?? fallback;
        }
        catch (JsonException)
        {
            return fallback;
        }
    }

    public static void Save<T>(string file, T value)
    {
        File.WriteAllText(file, JsonSerializer.Serialize(value));
    }
}
