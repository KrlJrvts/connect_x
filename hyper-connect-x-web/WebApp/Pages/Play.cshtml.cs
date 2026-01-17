using GameLib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class PlayModel : PageModel
{
    private readonly IGameStateRepository _repo;

    public PlayModel(IGameStateRepository repo)
    {
        _repo = repo;
    }

    public GameBrain Brain { get; private set; } = null!;
    public string GameId { get; private set; } = "";
    public string Message { get; set; } = "";
    public int? LastMoveRow { get; set; }
    public int? LastMoveCol { get; set; }

    public IActionResult OnGet(string id, int? lastRow = null, int? lastCol = null)
    {
        var state = _repo.Load(id);
        if (state == null) return RedirectToPage("/Index");

        Brain = GameBrain.ImportGameState(state);
        GameId = id;
        
        // Set last move for animation
        LastMoveRow = lastRow;
        LastMoveCol = lastCol;

        // If it's AI's turn, make ONE AI move (page will auto-refresh to continue)
        if (!Brain.IsGameOver && Brain.CurrentPlayer.IsAi)
        {
            MakeOneAiMove(id);
        }

        return Page();
    }

    public IActionResult OnPostMove(string id, int col)
    {
        var state = _repo.Load(id);
        if (state == null) return RedirectToPage("/Index");
        Brain = GameBrain.ImportGameState(state);

        if (Brain.CurrentPlayer.IsAi)
        {
            return RedirectToPage("Play", new { id = id });
        }

        var (row, gameOver, winnerId) = Brain.MakeMove(col);

        if (row == -1 && !gameOver)
        {
            Message = "Invalid move!";
            return RedirectToPage("Play", new { id = id });
        }

        var newState = Brain.ExportGameState(id);
        _repo.Save(newState);

        // Redirect with last move info for animation
        return RedirectToPage("Play", new { id = id, lastRow = row, lastCol = col });
    }

    private void MakeOneAiMove(string id)
    {
        if (Brain.IsGameOver || !Brain.CurrentPlayer.IsAi) return;

        var board = Brain.GetBoard();
        int cells = board.Width * board.Height;
        int depth = cells <= 30 ? 12 : cells <= 56 ? 8 : 6;

        var ai = new MinimaxAI(depth);
        int column = ai.ChooseMove(Brain);
        var (row, gameOver, winnerId) = Brain.MakeMove(column);

        var newState = Brain.ExportGameState(id);
        _repo.Save(newState);
        
        // Update last move for animation
        LastMoveRow = row;
        LastMoveCol = column;
    }
}