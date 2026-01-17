namespace PlayersLib;

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public ConsoleColor Color { get; set; }
    public char Symbol { get; set; }
    public bool IsAi { get; set; }
    
    public Player(int id, string name, ConsoleColor color, char symbol, bool isAi)
    {
        Id = id;
        Name = name;
        Color = color;
        Symbol = symbol;
        IsAi = isAi;
    }
}