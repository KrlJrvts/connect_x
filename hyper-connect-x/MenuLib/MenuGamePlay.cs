// MenuLib/MenuGamePlay.cs
namespace MenuLib;

using GameLib;
using PlayersLib;
using UI;

public class MenuGamePlay
{
    private readonly MenuContext _ctx;

    public MenuGamePlay(MenuContext ctx)
    {
        _ctx = ctx;
    }

    public void StartGame(string playerType)
    {
        if (_ctx.SelectedGameConfig is null)
            throw new InvalidOperationException("Select a game configuration before starting the game.");

        var config = _ctx.SelectedGameConfig;

        Player[] players = playerType switch
        {
            "h_vs_h" => new[]
            {
                new Player(1, "Player 1", ConsoleColor.Red,  '0', false),
                new Player(2, "Player 2", ConsoleColor.Yellow,'0', false)
            },
            "h_vs_ai" => new[]
            {
                new Player(1, "Player 1", ConsoleColor.Red,  'O', false),
                new Player(2, "AI",       ConsoleColor.Blue, '0', true)
            },
            "ai_vs_ai" => new[]
            {
                new Player(1, "AI 1", ConsoleColor.Red,  'O', true),
                new Player(2, "AI 2", ConsoleColor.Blue, 'O', true)
            },
            _ => new[]
            {
                new Player(1, "Player 1", ConsoleColor.Red,  '0', false),
                new Player(2, "Player 2", ConsoleColor.Yellow,'0', false)
            }
        };

        var gameBrain = new GameBrain(config, players);
        var ui = new GameUI(gameBrain, _ctx.StateRepository);
        ui.PlayGame();
    }

}