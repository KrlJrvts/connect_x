namespace Database;

public class GameConfigEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Rows { get; set; }
    public int Columns { get; set; }
    public int WinningSequence { get; set; }
    public bool IsCylindrical { get; set; }
    public bool IsPreset { get; set; }  // Add this property
}