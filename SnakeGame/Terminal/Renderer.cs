using SnakeGame.Game;

namespace SnakeGame.Terminal;

static class Renderer
{
    public static void DrawStatus(int score, bool isPaused, int boardSize)
    {
        Text.WriteLine((boardSize + 1) / 2, $"Score: {score}{(isPaused ? " - Paused" : "")}");
    }

    public static void UpdateCells(Dictionary<Position, Cell> cells, int boardSize)
    {
        foreach (KeyValuePair<Position, Cell> cell in cells)
            DrawCell(cell.Key, cell.Value, boardSize);
    }

    static void DrawCell(Position position, Cell cell, int boardSize)
    {
        (int r, int g, int b) = GetColorFromType(cell);

        Console.SetCursorPosition(
            Console.WindowWidth / 2 - boardSize + position.X * 2,
            Console.WindowHeight / 2 - boardSize / 2 + position.Y
        );

        // The ANSI escape sequence below is from Duck.ai (GPT-6 Luna)
        // Prompt: "Im looking for a way to display arbitrary colors in a terminal using C# currently using Console.BackgroundColor but thats limited to ConsoleColor"
        Console.Write($"\x1b[48;2;{r};{g};{b}m  \x1b[0m");
    }

    static (int, int, int) GetColorFromType(Cell cell) =>
        cell switch
        {
            Cell.Empty => (60, 180, 60),
            Cell.Body => (50, 140, 210),
            Cell.Head => (50, 120, 180),
            Cell.Apple => (150, 50, 50),
            _ => throw new ArgumentOutOfRangeException(nameof(cell)),
        };
}
