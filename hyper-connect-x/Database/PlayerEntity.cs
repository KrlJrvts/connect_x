namespace Database;

public class PlayerEntity
{
    public int Id { get; set; }
    public int GameStateId { get; set; }
    public GameStateEntity GameState { get; set; } = null!;

    public int Index { get; set; }              // 1, 2, ...
    public string Name { get; set; } = null!;
    public int Color { get; set; }              // ConsoleColor as int
    public string Symbol { get; set; } = null!;
    public bool IsAi { get; set; }
}
