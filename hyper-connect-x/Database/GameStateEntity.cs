namespace Database;

public class GameStateEntity
{
    public int Id { get; set; }
    public string SaveName { get; set; } = null!;
    public int GameConfigId { get; set; }
    public GameConfigEntity Config { get; set; } = null!;
    public int CurrentPlayerId { get; set; }
    public bool IsGameOver { get; set; }
    public int WinnerId { get; set; }
    public string BoardJson { get; set; } = null!;
    public List<PlayerEntity> PlayerEntities { get; set; } = new();

}