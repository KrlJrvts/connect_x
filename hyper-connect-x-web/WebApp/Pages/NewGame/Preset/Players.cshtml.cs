using Database;
using GameLib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlayersLib;

namespace WebApp.Pages.NewGame.Preset;

public class PlayersModel : PageModel
{
    private readonly ConnectXDbContext _context;
    private readonly IGameStateRepository _repo;

    public PlayersModel(ConnectXDbContext context, IGameStateRepository repo)
    {
        _context = context;
        _repo = repo;
    }

    [BindProperty] public int ConfigId { get; set; }
    [BindProperty] public string GameName { get; set; } = "";
    [BindProperty] public string Player1Name { get; set; } = "Player 1";
    [BindProperty] public string Player2Name { get; set; } = "Player 2";
    [BindProperty] public string GameMode { get; set; } = "h_vs_h";
    
    public string ConfigName { get; set; } = "";

    public IActionResult OnGet(int configId)
    {
        ConfigId = configId;
        var config = _context.GameConfigEntities.Find(configId);
        if (config == null) return RedirectToPage("/NewGame/Preset/Index");
        
        ConfigName = config.Name;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();

        var configEntity = _context.GameConfigEntities.Find(ConfigId);
        if (configEntity == null) return RedirectToPage("/NewGame/Preset/Index");

        var gameConfig = new GameConfig
        {
            Name = configEntity.Name,
            Rows = configEntity.Rows,
            Columns = configEntity.Columns,
            WinningSequence = configEntity.WinningSequence,
            IsCilinder = configEntity.IsCylindrical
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