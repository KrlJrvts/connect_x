using GameLib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages.LoadGame;

public class IndexModel : PageModel
{
    private readonly IGameStateRepository _repo;

    public IndexModel(IGameStateRepository repo)
    {
        _repo = repo;
    }

    public List<GameStateDto> SavedGames { get; set; } = new();

    public void OnGet()
    {
        SavedGames = _repo.LoadAll();
    }

    public IActionResult OnPostDelete(string id)
    {
        _repo.Delete(id);
        return RedirectToPage();
    }
}