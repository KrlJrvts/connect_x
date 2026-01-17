using GameLib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlayersLib;

namespace WebApp.Pages.NewGame.Custom;

public class PlayersModel : PageModel
{
    private readonly IGameStateRepository _repo;

    public PlayersModel(IGameStateRepository repo)
    {
        _repo = repo;
    }

    [BindProperty] public int CustomRows { get; set; } = 6;
    [BindProperty] public int CustomColumns { get; set; } = 7;
    [BindProperty] public int CustomWinSequence { get; set; } = 4;
    [BindProperty] public bool IsCylindrical { get; set; } = false;
    
    [BindProperty] public string GameName { get; set; } = "";
    [BindProperty] public string Player1Name { get; set; } = "Player 1";
    [BindProperty] public string Player2Name { get; set; } = "Player 2";
    [BindProperty] public string GameMode { get; set; } = "h_vs_h";

    public void OnGet(int rows = 6, int cols = 7, int win = 4, bool cyl = false)
    {
        CustomRows = rows;
        CustomColumns = cols;
        CustomWinSequence = win;
        IsCylindrical = cyl;
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();

        var gameConfig = new GameConfig
        {
            Name = $"Custom - {CustomColumns}x{CustomRows}, {CustomWinSequence} to win" + 
                   (IsCylindrical ? " (cylindrical)" : ""),
            Rows = CustomRows,
            Columns = CustomColumns,
            WinningSequence = CustomWinSequence,
            IsCilinder = IsCylindrical
        };

        Player[] players = GameMode switch
        {
            "h_vs_h" => new[]
            {
                new Player(1, Player1Name, ConsoleColor.Red, 'X', false),
                new Player(2, Player2Name, ConsoleColor.Yellow, 'O', false)
            },
            "h_vs_ai" => new[]
            {
                new Player(1, Player1Name, ConsoleColor.Red, 'X', false),
                new Player(2, "AI", ConsoleColor.Blue, 'O', true)
            },
            "ai_vs_ai" => new[]
            {
                new Player(1, "AI 1", ConsoleColor.Red, 'X', true),
                new Player(2, "AI 2", ConsoleColor.Blue, 'O', true)
            },
            _ => new[]
            {
                new Player(1, Player1Name, ConsoleColor.Red, 'X', false),
                new Player(2, Player2Name, ConsoleColor.Yellow, 'O', false)
            }
        };

        var brain = new GameBrain(gameConfig, players);
        var gameState = brain.ExportGameState(GameName);
        _repo.Save(gameState);

        return RedirectToPage("/Play", new { id = GameName });
    }
}