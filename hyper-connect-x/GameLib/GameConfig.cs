namespace GameLib;

public class GameConfig
{
    public int Rows { get; set; } = default!;
    public int Columns { get; set; } = default!;
    public int WinningSequence { get; set; } = default!;
    public bool IsCilinder { get; set; } = default!;
    public string Name { get; set; } = default!;
    
    public static GameConfig CreateGameConfig(int rows, int columns, int winningSequence, bool isCylindrical, string name)
    {
        return new GameConfig
        {
            Rows = rows,
            Columns = columns,
            WinningSequence = winningSequence,
            IsCilinder = isCylindrical,
            Name = name
        };
    }



}