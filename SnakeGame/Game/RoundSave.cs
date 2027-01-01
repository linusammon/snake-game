namespace SnakeGame.Game;

record RoundSave(
    Settings Settings,
    int Score,
    bool IsPaused,
    bool Penalized,
    Direction Direction,
    Direction NextDirection,
    Position[] Snake,
    Position[] Apples,
    DateTime SavedAt
);
