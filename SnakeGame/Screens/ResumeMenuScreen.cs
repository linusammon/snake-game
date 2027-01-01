using SnakeGame.Game;
using SnakeGame.Storage;

namespace SnakeGame.Screens;

class ResumeMenuScreen : MenuScreen
{
    protected override string? Hints => "[Up/Down] Navigate | [Enter] Select | [Esc] Menu";

    protected override string[] Header => ["SAVES"];

    protected override List<MenuItem> Items { get; } = BuildMenuItems();

    protected override Screen? Back() => new MainMenuScreen();

    static List<MenuItem> BuildMenuItems()
    {
        LinkedList<RoundSave> saves = LoadSaves();

        if (saves.Count == 0)
            return [new("No saves available")];

        return [.. saves.Select(ToMenuItem)];
    }

    static MenuItem ToMenuItem(RoundSave save)
    {
        return new MenuItem($"{save.SavedAt:g} - Score: {save.Score}")
        {
            Select = () => Resume(save),
        };
    }

    static Screen Resume(RoundSave save)
    {
        LinkedList<RoundSave> saves = LoadSaves();
        saves.Remove(saves.First(s => s.SavedAt == save.SavedAt));
        JsonStore.Save(JsonStore.SavesFile, saves);

        return new GameScreen(new Round(save));
    }

    static LinkedList<RoundSave> LoadSaves() =>
        JsonStore.Load<LinkedList<RoundSave>>(JsonStore.SavesFile, []);
}
