namespace SnakeGame.Terminal;

using System.Drawing;
using Game;

static class Renderer
{
    public static void DrawStatus(int score, bool isPaused, int boardSize)
    {
        Console.SetCursorPosition(0, Console.WindowHeight / 2 + (boardSize + 1) / 2);
        Console.Write(Program.Center($"Score: {score}{(isPaused ? " - Paused" : "")}"));
    }

    public static void UpdateCells(Dictionary<Position, Cell> cells, int boardSize)
    {
        foreach (KeyValuePair<Position, Cell> cell in cells)
            DrawCell(cell.Key, cell.Value, boardSize);
    }

    static void DrawCell(Position position, Cell cell, int boardSize)
    {
        Color color = GetColorFromType(cell);

        Console.SetCursorPosition(
            Console.WindowWidth / 2 - boardSize + position.X * 2,
            Console.WindowHeight / 2 - boardSize / 2 + position.Y
        );

        Console.Write($"\x1b[48;2;{color.R};{color.G};{color.B}m  \x1b[0m");
    }

    static Color GetColorFromType(Cell cell) =>
        cell switch
        {
            Cell.Empty => Color.FromArgb(60, 180, 60),
            Cell.Body => Color.FromArgb(50, 140, 210),
            Cell.Head => Color.FromArgb(50, 120, 180),
            Cell.Apple => Color.FromArgb(150, 50, 50),
            _ => throw new ArgumentOutOfRangeException(nameof(cell)),
        };
}
