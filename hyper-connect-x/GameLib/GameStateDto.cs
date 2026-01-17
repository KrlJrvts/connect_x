namespace GameLib;

using PlayersLib;

public class GameStateDto
{
    public string SaveName { get; set; } = null!;
    
    
    // Game setup
    public GameConfig Config { get; set; } = null!;
    public Player[] Players { get; set; } = Array.Empty<Player>();
    
    public int[][] Board { get; set; } = Array.Empty<int[]>();
    public int CurrentPlayerId { get; set; }
    public bool IsGameOver { get; set; }
    public int WinnerId { get; set; }
}