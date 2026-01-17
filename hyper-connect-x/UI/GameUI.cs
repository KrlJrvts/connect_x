using System.Text;
using Utils;

namespace UI;

using GameLib;
using BoardLib;
using PlayersLib;

public class GameUI
{
    private readonly GameBrain _gameBrain;
    private readonly IGameStateRepository _stateRepository;
    private readonly MinimaxAI _ai; // NEW: our AI (minimax + alpha-beta)
    private const int AnimationFrame = 1000;

    public GameUI(GameBrain gameBrain, IGameStateRepository stateRepository)
    {
        _gameBrain = gameBrain;
        _stateRepository = stateRepository;

        // Pick a depth that feels good for different board sizes:
        // - small boards (<= 30 cells) → deeper search
        // - regular size (up to ~56 cells) → medium depth
        // - very large boards → shallow but fast
        var board = _gameBrain.GetBoard();
        int cells = board.Width * board.Height;
        int depth = cells <= 30 ? 20 : cells <= 60 ? 12 : 6;

        _ai = new MinimaxAI(depth);
    }
    
    
    private void RenderBoard(
        int? highlightColumn = null,
        int? highlightRow = null,
        PlayersLib.Player? ghostPlayer = null,
        int? suppressRow = null,
        int? suppressCol = null)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Clear();
        var board = _gameBrain.GetBoard();

        const int cellWidth = 3;
        string H = new string('─', cellWidth);

        Console.WriteLine($"Game mode: {_gameBrain.Config.Name}");
        if (_gameBrain.Config.IsCilinder) Console.WriteLine("Board is cylindrical - pieces wrap around");

        // top border
        Console.Write("┌");
        for (int c = 0; c < board.Width; c++)
            Console.Write(H + (c == board.Width - 1 ? "┐" : "┬"));
        Console.WriteLine();

        // rows
        for (int r = 0; r < board.Height; r++)
        {
            Console.Write("│");
            for (int c = 0; c < board.Width; c++)
            {
                bool isGhost = (highlightRow.HasValue && highlightColumn.HasValue &&
                                r == highlightRow.Value && c == highlightColumn.Value);

                int piece = board.GetPiece(r, c);

                // NEW: hide the real piece at the landing cell during animation
                if (suppressRow.HasValue && suppressCol.HasValue &&
                    r == suppressRow.Value && c == suppressCol.Value && !isGhost)
                {
                    piece = 0; // pretend empty while animating
                }

                char symbol = ' ';
                ConsoleColor? color = null;

                if (isGhost)
                {
                    var p = ghostPlayer ?? _gameBrain.CurrentPlayer;
                    symbol = p.Symbol != '\0' ? p.Symbol : '●';
                    color = p.Color;
                }
                else if (piece > 0)
                {
                    var p = _gameBrain.Players[piece - 1];
                    symbol = p.Symbol != '\0' ? p.Symbol : '●';
                    color = p.Color;
                }

                if (color.HasValue) Console.ForegroundColor = color.Value;
                string cell = symbol.ToString().PadLeft((cellWidth + 1) / 2).PadRight(cellWidth);
                Console.Write(cell);
                Console.ResetColor();
                Console.Write("│");
            }

            Console.WriteLine();

            if (r < board.Height - 1)
            {
                Console.Write("├");
                for (int c = 0; c < board.Width; c++)
                    Console.Write(H + (c == board.Width - 1 ? "┤" : "┼"));
                Console.WriteLine();
            }
        }

        // bottom border
        Console.Write("└");
        for (int c = 0; c < board.Width; c++)
            Console.Write(H + (c == board.Width - 1 ? "┘" : "┴"));
        Console.WriteLine();

        // column labels
        Console.Write(" ");
        for (int c = 0; c < board.Width; c++)
        {
            var label = ((c + 1).ToString()).PadLeft((cellWidth + 1) / 2).PadRight(cellWidth);
            if (c == highlightColumn) Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(label + " ");
            Console.ResetColor();
        }

        Console.WriteLine();
    }

    private void AnimateMove(int column, int landingRow, PlayersLib.Player movingPlayer)
    {
        for (int row = 0; row < landingRow; row++)
        {
            RenderBoard(column, row, movingPlayer, suppressRow: landingRow, suppressCol: column);
            Thread.Sleep(AnimationFrame);
        }

        RenderBoard(column, landingRow, movingPlayer);

        Console.WriteLine($"Game mode: {_gameBrain.Config.Name}");
        if (_gameBrain.Config.IsCilinder)
            Console.WriteLine("Board is cylindrical - pieces wrap around");
    }
    
    public bool PlayGame()
    {
        bool quitToMain = false;

        while (!_gameBrain.IsGameOver)
        {
            var currentPlayer = _gameBrain.CurrentPlayer;

            if (currentPlayer.IsAi)
            {
                RenderBoard();
                Console.Write("\n");
                WriteColored(currentPlayer.Name, currentPlayer.Color);
                Console.WriteLine(" (AI) is thinking...");

                int column = _ai.ChooseMove(_gameBrain);
                var movingPlayer = _gameBrain.CurrentPlayer;

                var (row, gameOver, winnerId) = _gameBrain.MakeMove(column);
                AnimateMove(column, row, movingPlayer);
                // loop continues; next player (human or AI) will move
            }
            else
            {
                // ---------------- HUMAN TURN (original flow) ----------------
                RenderBoard();

                Console.Write("\n");
                WriteColored(currentPlayer.Name, currentPlayer.Color);
                Console.WriteLine(" to move");
                Console.Write("Enter column , 's' to save or 'q' to quit to Main Menu): ");
                var input = Console.ReadLine()?.Trim();

                // Save-on-demand
                if (string.Equals(input, "s", StringComparison.OrdinalIgnoreCase))
                {
                    AskSaveNow();
                    continue; // keep playing
                }

                // Quit to main (offer to save, then return to caller)
                if (string.Equals(input, "q", StringComparison.OrdinalIgnoreCase))
                {
                    AskSaveNow();
                    quitToMain = true;
                    break; // exit loop immediately
                }

                // Normal numeric move
                if (int.TryParse(input, out int column) && column >= 1 && column <= _gameBrain.GetBoard().Width)
                {
                    column = column - 1;

                    if (_gameBrain.CanMakeMove(column))
                    {
                        var movingPlayer = _gameBrain.CurrentPlayer;
                        var (row, gameOver, winnerId) = _gameBrain.MakeMove(column);
                        AnimateMove(column, row, movingPlayer);
                    }
                    else
                    {
                        Console.WriteLine("Invalid move");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(true);
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                }
            }
        }

        // If player requested to quit to main, skip the summary and return
        if (quitToMain) return true;

        // Regular end-of-game summary
        RenderBoard();

        if (_gameBrain.WinnerId > 0)
        {
            Console.WriteLine($"Winner is {_gameBrain.Players[_gameBrain.WinnerId - 1].Name}");
        }
        else
        {
            Console.WriteLine("Game is a draw");
        }

        Console.WriteLine("Press any key to exit");
        Console.ReadKey(true);

        return false; // game finished normally
    }

    private void AskSaveNow()
    {
        Console.WriteLine("Save game now? (y/n)");
        var input = Console.ReadLine();
        bool saveNow = string.Equals(input, "y", StringComparison.OrdinalIgnoreCase);

        if (!saveNow) return;

        Console.WriteLine("Enter save name: ");
        var saveName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(saveName))
        {
            Console.WriteLine("Can't save, please enter name.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            return;
        }

        var gameState = _gameBrain.ExportGameState(saveName!);
        _stateRepository.Save(gameState);
        Console.WriteLine($"Game saved as {saveName}");
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
    }

    private static void WriteColored(string text, ConsoleColor color)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ForegroundColor = prev;
    }
}
