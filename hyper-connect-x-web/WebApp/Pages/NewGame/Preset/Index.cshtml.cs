using Database;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages.NewGame.Preset;

public class IndexModel : PageModel
{
    private readonly ConnectXDbContext _context;

    public IndexModel(ConnectXDbContext context)
    {
        _context = context;
    }

    public List<GameConfigEntity> Configs { get; set; } = new();

    public void OnGet()
    {
        Configs = _context.GameConfigEntities
            .Where(c => c.IsPreset)
            .ToList();
    }
}