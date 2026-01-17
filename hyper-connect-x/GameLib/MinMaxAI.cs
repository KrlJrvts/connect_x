// GameLib/MinimaxAI.cs
using System;
using System.Collections.Generic;
using System.Linq;
using BoardLib;

namespace GameLib;

/// <summary>
/// Beginner-friendly Connect-X AI using Minimax + Alpha-Beta pruning.
/// Works for any board size and for cylindrical/non-cylindrical boards.
/// The AI never touches your real board; it simulates on an int[,] copy.
/// </summary>
public class MinimaxAI
{
    private readonly int _maxDepth;

    public MinimaxAI(int maxDepth = 5)
    {
        _maxDepth = Math.Max(1, maxDepth);
    }

    /// <summary>
    /// Entry point: pick the best column for the current player.
    /// </summary>
    public int ChooseMove(GameBrain brain)
    {
        var boardObj = brain.GetBoard();
        var config   = brain.Config;

        // Copy current board into a simple 2D array for safe simulation.
        var board = ReadBoard(boardObj);

        int aiId       = brain.CurrentPlayer.Id;
        int opponentId = brain.Players.First(p => p.Id != aiId).Id; // game is 2-player

        var validCols = GetValidColumns(board);
        if (validCols.Count == 0) return 0; // board full; should not happen before IsGameOver

        // Order: try center columns first (usually improves pruning).
        validCols = OrderColumnsCenterFirst(validCols, board.GetLength(1));

        int bestScore = int.MinValue;
        int bestCol   = validCols[0];

        int alpha = int.MinValue;
        int beta  = int.MaxValue;

        foreach (var col in validCols)
        {
            if (!TryDropPiece(board, col, aiId, out int row)) continue;

            int score = Minimax(board, depth: _maxDepth - 1, maximizing: false,
                                alpha, beta, aiId, opponentId, config);

            UndoDrop(board, col, row);

            if (score > bestScore)
            {
                bestScore = score;
                bestCol = col;
            }

            alpha = Math.Max(alpha, bestScore);
            if (beta <= alpha) break; // alpha–beta pruning
        }

        return bestCol;
    }

    // ---------------------------
    // Minimax + Alpha-Beta core
    // ---------------------------
    private int Minimax(int[,] board, int depth, bool maximizing,
                        int alpha, int beta, int aiId, int opponentId, GameConfig config)
    {
        // Terminal checks
        if (HasWon(board, aiId, config)) return 1_000_000 + depth;     // prefer quicker wins
        if (HasWon(board, opponentId, config)) return -1_000_000 - depth; // avoid losses (prefer delaying)
        if (IsBoardFull(board) || depth == 0) return EvaluateBoard(board, aiId, opponentId, config);

        var validCols = GetValidColumns(board);
        if (validCols.Count == 0) return 0;

        // Move ordering helps pruning (center-first).
        validCols = OrderColumnsCenterFirst(validCols, board.GetLength(1));

        if (maximizing)
        {
            int best = int.MinValue;
            foreach (var col in validCols)
            {
                if (!TryDropPiece(board, col, aiId, out int row)) continue;

                int val = Minimax(board, depth - 1, false, alpha, beta, aiId, opponentId, config);
                UndoDrop(board, col, row);

                best = Math.Max(best, val);
                alpha = Math.Max(alpha, best);
                if (beta <= alpha) break;
            }
            return best;
        }
        else
        {
            int best = int.MaxValue;
            foreach (var col in validCols)
            {
                if (!TryDropPiece(board, col, opponentId, out int row)) continue;

                int val = Minimax(board, depth - 1, true, alpha, beta, aiId, opponentId, config);
                UndoDrop(board, col, row);

                best = Math.Min(best, val);
                beta = Math.Min(beta, best);
                if (beta <= alpha) break;
            }
            return best;
        }
    }

    // ---------------------------
    // Heuristic evaluation
    // ---------------------------
    private static int EvaluateBoard(int[,] board, int me, int opp, GameConfig cfg)
    {
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);
        int win  = cfg.WinningSequence;
        bool cyl = cfg.IsCilinder;

        // Simple, clear scoring rules:
        // - win/loss are handled in Minimax terminal check.
        // - count "windows" of length = WinningSequence in all 4 directions.
        // - award points for my open lines, subtract for opponent's.
        int score = 0;

        // Center column preference (helps offensive play)
        int center = cols / 2;
        for (int r = 0; r < rows; r++)
        {
            if (board[r, center] == me) score += 3;
            if (board[r, center] == opp) score -= 3;
        }

        // All four directions: (dr,dc)
        var dirs = new (int dr, int dc)[] { (0, 1), (1, 0), (1, 1), (1, -1) };

        foreach (var (dr, dc) in dirs)
        {
            // Start from every cell; collect a window of 'win' cells if possible
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int meCount = 0, oppCount = 0, emptyCount = 0;
                    bool ok = true;

                    for (int i = 0; i < win; i++)
                    {
                        int nr = r + dr * i;
                        int nc = c + dc * i;

                        // Cylindrical: wrap columns; rows must remain in bounds.
                        if (cyl)
                        {
                            if (nr < 0 || nr >= rows)
                            {
                                ok = false; break;
                            }
                            nc = Mod(nc, cols); // wrap horizontally
                        }
                        else
                        {
                            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols)
                            {
                                ok = false; break;
                            }
                        }

                        int cell = board[nr, nc];
                        if (cell == 0) emptyCount++;
                        else if (cell == me) meCount++;
                        else if (cell == opp) oppCount++;
                    }

                    if (!ok) continue;

                    // If both sides occupy the window, it's blocked and not useful.
                    if (meCount > 0 && oppCount > 0) continue;

                    // Strong simple weights (tuned for clarity over perfect play)
                    if (meCount == win) score += 1_000_000;
                    else if (meCount == win - 1 && emptyCount == 1) score += 10_000;
                    else if (meCount == win - 2 && emptyCount >= 2) score += 100;
                    else if (meCount == win - 3 && emptyCount >= 3) score += 10;

                    if (oppCount == win) score -= 1_000_000;
                    else if (oppCount == win - 1 && emptyCount == 1) score -= 10_000;
                    else if (oppCount == win - 2 && emptyCount >= 2) score -= 100;
                    else if (oppCount == win - 3 && emptyCount >= 3) score -= 10;
                }
            }
        }

        return score;
    }

    // ---------------------------
    // Win / utility helpers
    // ---------------------------
    private static bool HasWon(int[,] b, int player, GameConfig cfg)
    {
        int rows = b.GetLength(0);
        int cols = b.GetLength(1);
        int win  = cfg.WinningSequence;
        bool cyl = cfg.IsCilinder;

        var dirs = new (int dr, int dc)[] { (0, 1), (1, 0), (1, 1), (1, -1) };

        foreach (var (dr, dc) in dirs)
        {
            for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                bool ok = true;
                for (int i = 0; i < win; i++)
                {
                    int nr = r + dr * i;
                    int nc = c + dc * i;

                    if (cyl)
                    {
                        if (nr < 0 || nr >= rows) { ok = false; break; }
                        nc = Mod(nc, cols);
                    }
                    else
                    {
                        if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) { ok = false; break; }
                    }

                    if (b[nr, nc] != player) { ok = false; break; }
                }
                if (ok) return true;
            }
        }

        return false;
    }

    private static bool IsBoardFull(int[,] b)
    {
        int cols = b.GetLength(1);
        for (int c = 0; c < cols; c++)
        {
            if (b[0, c] == 0) return false;
        }
        return true;
    }

    private static List<int> GetValidColumns(int[,] b)
    {
        int cols = b.GetLength(1);
        var list = new List<int>(cols);
        for (int c = 0; c < cols; c++)
            if (b[0, c] == 0) list.Add(c);
        return list;
    }

    private static List<int> OrderColumnsCenterFirst(List<int> cols, int width)
    {
        int center = width / 2;
        return cols.OrderBy(c => Math.Abs(c - center)).ToList();
    }

    private static bool TryDropPiece(int[,] b, int col, int player, out int row)
    {
        row = -1;
        int rows = b.GetLength(0);
        for (int r = rows - 1; r >= 0; r--)
        {
            if (b[r, col] == 0)
            {
                b[r, col] = player;
                row = r;
                return true;
            }
        }
        return false; // column full
    }

    private static void UndoDrop(int[,] b, int col, int row)
    {
        if (row >= 0) b[row, col] = 0;
    }

    private static int[,] ReadBoard(Board board)
    {
        int rows = board.Height;
        int cols = board.Width;
        var copy = new int[rows, cols];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                copy[r, c] = board.GetPiece(r, c);
        return copy;
    }

    private static int Mod(int a, int m)
    {
        int x = a % m;
        return x < 0 ? x + m : x;
    }
}
