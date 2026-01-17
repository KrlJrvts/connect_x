# MinimaxAI — How It Works (Beginner-Friendly)

> This document explains the AI logic used in `MinimaxAI.cs`: what **minimax** is, how **alpha–beta pruning** speeds it up, what the **heuristic** scores, and how **cylindrical** boards are handled.

---

## TL;DR

- **Goal:** pick the column that leads to the best eventual outcome for the current player.
- **Method:** **minimax** (we maximize, opponent minimizes).
- **Speed-up:** **alpha–beta pruning** (skip branches that can’t change the decision).
- **Stop conditions:** win/loss, full board, or depth limit.
- **Heuristic:** reward our open lines and penalize the opponent’s; small center bias.

---

## The Big Picture

On your AI turn, we **simulate** every valid column, look ahead a few moves, and score each future. The algorithm picks the move with the highest score (best for us).

```
My turn (maximize)
 ├─ Try column 0 → Opponent turn (minimize) → …
 ├─ Try column 1 → Opponent turn (minimize) → …
 └─ Try column 2 → Opponent turn (minimize) → …
```

- **Maximizing layer** (our turn): pick the child with the **highest** score.
- **Minimizing layer** (opponent): “they” pick the child with the **lowest** score.

This repeats until the game ends or we hit a depth limit.

---

## Key Entry Points (from the code)

- `ChooseMove(GameBrain brain)`: returns the **best column** to play now.
- `Minimax(… maximizing, alpha, beta …)`: the recursive search.
- `EvaluateBoard(…)`: heuristic score when depth limit is reached.
- `HasWon(…)`, `IsBoardFull(…)`: quick terminal checks.
- `TryDropPiece(…)` / `UndoDrop(…)`: safe simulation on a copied board.
- `OrderColumnsCenterFirst(…)`: move ordering to help pruning.

---

## Step-by-Step: What Happens on an AI Turn

1. **Copy** the real board into an `int[,]` (we never mutate the real board while thinking).
2. **Collect valid columns** (top cell of the column is empty).
3. **Order** them **center-first** (helps both play quality and pruning).
4. For each column:
    - **Drop** our piece on the copy.
    - **Recurse** with `Minimax(…, maximizing: false)` for the opponent.
    - **Undo** the drop.
    - Track the **best score** and **best column**.
5. Return the best column to the UI (which then makes the real move + animation).

---

## Minimax (with Alpha–Beta)

### Pseudocode (plain and friendly)

```text
function MINIMAX(board, depth, maximizing, alpha, beta):
    if ai_won(board):     return +1_000_000 + depth
    if opp_won(board):    return -1_000_000 - depth
    if board_full(board): return 0
    if depth == 0:        return EvaluateBoard(board)

    validMoves = getValidColumns(board)
    orderCenterFirst(validMoves)

    if maximizing:
        best = -∞
        for move in validMoves:
            drop(board, move, AI)
            val = MINIMAX(board, depth-1, minimizing, alpha, beta)
            undo(board, move)
            best = max(best, val)
            alpha = max(alpha, best)
            if beta <= alpha: break   // prune
        return best
    else:
        best = +∞
        for move in validMoves:
            drop(board, move, OPP)
            val = MINIMAX(board, depth-1, maximizing, alpha, beta)
            undo(board, move)
            best = min(best, val)
            beta = min(beta, best)
            if beta <= alpha: break   // prune
        return best
```

### Why Alpha–Beta Helps

- **Alpha**: the best score the maximizer (us) can already guarantee.
- **Beta**: the best score the minimizer (opponent) can already guarantee.

If we can prove a branch can’t possibly beat what we already have, we **stop exploring it**. This doesn’t change the final answer, just makes it **faster**.

---

## Terminal Checks (Fast Exits)

Before recursing:

- `HasWon(me)` → return `+1_000_000 + depth` (prefer **faster** wins).
- `HasWon(opp)` → return `-1_000_000 - depth` (prefer **delaying** losses).
- `IsBoardFull` → return `0` (draw).
- `depth == 0` → return `EvaluateBoard(board)` (heuristic guess).

The `± depth` tweak makes the AI choose **quicker wins** and **slower losses**.

---

## Heuristic: How We Score Non-Final Positions

When we stop early (depth limit), we rate the board with a simple, readable heuristic:

1. **Center bias**  
   A small bonus for our pieces in the center column; small penalty for theirs.
    - Why? From the center you can build more types of winning lines and block more of theirs.

2. **“Windows” of length `WinningSequence`**  
   We scan every possible window in four directions:
    - Horizontal `(0, +1)`
    - Vertical `(+1, 0)`
    - Diagonal down-right `(+1, +1)`
    - Diagonal down-left `(+1, −1)`

   For each window:
    - Count our pieces (`meCount`), their pieces (`oppCount`), and empties.
    - If both sides appear → **blocked** (ignore).
    - Otherwise score by pattern strength (example weights):
        - `meCount == win` → `+1_000_000`
        - `meCount == win - 1` & one empty → `+10_000`
        - `meCount == win - 2` & ≥2 empties → `+100`
        - `meCount == win - 3` & ≥3 empties → `+10`
        - Mirror as **negative** for opponent patterns.

These weights are clear “big > medium > small” scales—not magical numbers—chosen for readability and reliable behavior.

---

## Cylindrical Boards (Horizontal Wrap)

If `IsCilinder` is **true**:
- We **wrap columns** using `Mod(col, width)` when scanning or stepping sideways.
- Rows **do not** wrap (top and bottom are still boundaries).

This preserves the same evaluation and win detection on wraparound boards.

---

## Safe Simulation

- `TryDropPiece` finds the **lowest empty** row in a column and places a piece.
- We always **undo** the exact cell after exploring a move.
- This lets us explore “what-if” futures without touching the real game state.

---

## Move Ordering: Center-First

We sort valid columns by distance to the center:

```
cols.OrderBy(c => |c - center|)
```

Benefits:
- Tries likely-good moves earlier (center control).
- Gives alpha–beta stronger bounds sooner → more **pruning**, less work.

---

## Choosing Search Depth (Performance vs. Strength)

- Branching factor (choices per move) ≈ 7 on typical boards.
- Cost grows roughly like `b^d`.
- Practical rule in the constructor:
    - **Small boards** (≤ ~30 cells): deeper (e.g., 6).
    - **Medium boards** (≤ ~56 cells): medium (e.g., 5).
    - **Large boards**: shallow (e.g., 3) to keep turns snappy.

You can expose this as **Easy/Normal/Hard** by mapping to depths.

---

## Quick Complexity Intuition

- Without pruning: `O(b^d)` nodes.
- With good move ordering + alpha–beta: closer to `O(b^(d/2))` in best cases.
- In practice, pruning is the difference between “instant” and “too slow”.

---

## Common Q&A

**Q: Why ignore windows containing both colors?**  
A: Neither side can complete that window without removing the other’s piece (impossible), so it’s not a live threat.

**Q: Why add `± depth` to win/loss scores?**  
A: Prefer **faster** wins and **later** losses; it breaks ties sensibly.

**Q: Isn’t a win already caught before `EvaluateBoard`?**  
A: Yes—terminal checks run first. The big win/loss weights in the heuristic keep scale consistent if depth hits 0 before we check again; it’s harmless redundancy.

---

## Nice Next Steps (Optional)

- **Difficulty levels:** map Easy/Normal/Hard → depth 3/5/7.
- **Transposition table:** cache board scores to speed up mid/late game.
- **Iterative deepening:** search 1, then 2, then 3… (great if you later add a time cap).
- **Heuristic upgrades:** distinguish open-ended threes vs. capped threes, add gravity-aware features, etc.

---

## File Pointers

- **Engine:** `MinimaxAI.cs`
- **UI integration:** `GameUI.cs` (constructs `MinimaxAI` with a sensible depth and auto-plays on AI turns)

---

*That’s it! With these pieces, you’ve got a clean, understandable AI that plays solidly and stays fast enough for classroom-sized boards.*
