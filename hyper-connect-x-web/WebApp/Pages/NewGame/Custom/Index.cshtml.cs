using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages.NewGame.Custom;

public class IndexModel : PageModel
{
    [BindProperty] public int CustomRows { get; set; } = 6;
    [BindProperty] public int CustomColumns { get; set; } = 7;
    [BindProperty] public int CustomWinSequence { get; set; } = 4;
    [BindProperty] public bool IsCylindrical { get; set; } = false;

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        // max allowed win length = smaller side of the board
        var maxWin = Math.Min(CustomRows, CustomColumns);

        // Rows: min + max
        if (CustomRows < 4 || CustomRows > 20)
        {
            ModelState.AddModelError(nameof(CustomRows),
                "Rows must be between 4 and 20.");
        }

        // Columns: min + max
        if (CustomColumns < 4 || CustomColumns > 20)
        {
            ModelState.AddModelError(nameof(CustomColumns),
                "Columns must be between 4 and 20.");
        }

        // Winning sequence: min + max (max depends on rows/cols)
        if (CustomWinSequence < 3)
        {
            ModelState.AddModelError(nameof(CustomWinSequence),
                "Winning sequence length must be at least 3.");
        }
        else if (CustomWinSequence > maxWin)
        {
            ModelState.AddModelError(nameof(CustomWinSequence),
                $"Winning sequence length cannot be greater than {maxWin} " +
                "(the smaller of rows and columns).");
        }

        // If anything is invalid, redisplay the form with errors
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // All good → continue
        return RedirectToPage("/NewGame/Custom/Players", new
        {
            rows = CustomRows,
            cols = CustomColumns,
            win = CustomWinSequence,
            cyl = IsCylindrical
        });
    }
}