
using PlayersLib;
using BoardLib;


namespace GameLib;


public class GameBrain
{
    private readonly Board _board;
    public GameConfig Config { get; }
    public Player[] Players { get; }
    private int _currentPlayerId;
    private bool _gameOver;
    private int _winnerId;

    public GameStateDto ExportGameState(string saveName)
    {
        var board = GetBoard();
        var data = new int[board.Height][];
        for (int r = 0; r < board.Height; r++)
        {
            data[r] = new int[board.Width];
            for (int c = 0; c < board.Width; c++)
            {
                data[r][c] = board.GetPiece(r, c);
            }
        }

        return new GameStateDto
        {
            SaveName = saveName,
            Config = Config,
            Players = Players,
            Board = data,
            CurrentPlayerId = Array.IndexOf(Players, CurrentPlayer),
            IsGameOver = IsGameOver,
            WinnerId = WinnerId
        };
    }

    public static GameBrain ImportGameState(GameStateDto state)
    {
        var brain = new GameBrain(state.Config, state.Players);
        var board = brain.GetBoard();

        // Defensive checks for legacy/invalid saves
        if (state.Board != null && state.Board.Length > 0)
        {
            // Iterate within the overlap between saved data and current board
            int maxSavedRows = state.Board.Length;
            int rows = Math.Min(board.Height, maxSavedRows);

            for (int c = 0; c < board.Width; c++)
            {
                for (int r = rows - 1; r >= 0; r--)
                {
                    // Some saved rows may be null or shorter
                    var savedRow = state.Board[r];
                    if (savedRow == null) continue;

                    int cols = Math.Min(board.Width, savedRow.Length);
                    if (c >= cols) continue;

                    int value = savedRow[c];
                    if (value != 0)
                    {
                        board.PlacePiece(c, value);
                    }
                }
            }
        }

        // Clamp current player index safely to players array bounds
        brain._currentPlayerId = Math.Clamp(state.CurrentPlayerId, 0, state.Players.Length - 1);
        brain._gameOver = state.IsGameOver;
        brain._winnerId = state.WinnerId;
        return brain;
    }
    
    
    public GameBrain(GameConfig config, Player[] players)
    {
        Config = config;
        _board = new Board(config.Columns, config.Rows, config.IsCilinder);
        Players = players;
        _currentPlayerId = 0;
        _gameOver = false;
        _winnerId = -1;
    }
    
    public Player CurrentPlayer => Players[_currentPlayerId];
    public bool IsGameOver => _gameOver;
    public int WinnerId => _winnerId;

    public bool CanMakeMove(int column)
    {
        return !_gameOver && _board.CanPlacePices(column);
    }

    public (int row,bool gameOver, int column) MakeMove(int column)
    {
        if (_gameOver || !_board.CanPlacePices(column))
            return (-1, _gameOver, _winnerId);

        int row = _board.PlacePiece(column, CurrentPlayer.Id);

        if (CheckWin(row, column))
        {
            _gameOver = true;
            _winnerId = CurrentPlayer.Id;
        } 
        else if (_board.IsFull())
        {
            _gameOver = true;
        }
        else
        {
            _currentPlayerId = (_currentPlayerId + 1) % Players.Length;
        }
        return (row, _gameOver, _winnerId);
    }
    
    private bool CheckWin(int row, int column)
    {
        int playerId = _board.GetPiece(row, column);

        // Check horizontal, vertical, and both diagonal directions
        return CheckDirection(row, column, 0, 1, playerId) || // Horizontal
               CheckDirection(row, column, 1, 0, playerId) || // Vertical
               CheckDirection(row, column, 1, 1, playerId) || // Diagonal (/)
               CheckDirection(row, column, 1, -1, playerId);  // Diagonal (\)
    }

    private bool CheckDirection(int row, int column, int rowDelta, int colDelta, int playerId)
    {
        int count = 1; // Start with 1 for the piece just placed

        // Check in the positive direction
        count += CountInDirection(row, column, rowDelta, colDelta, playerId);

        // Check in the negative direction
        count += CountInDirection(row, column, -rowDelta, -colDelta, playerId);

        return count >= Config.WinningSequence;
    }

    private int CountInDirection(int row, int column, int rowDelta, int colDelta, int playerId)
    {
        int count = 0;
        int r = row + rowDelta;
        int c = column + colDelta;

        while (IsValidPosition(r, c) && _board.GetPiece(r, c) == playerId)
        {
            count++;
            r += rowDelta;
            c += colDelta;

            if (Config.IsCilinder && colDelta != 0)
            {
                c = ((c % _board.Width) + _board.Width) % _board.Width;
            }
        }

        return count;
    }

    private bool IsValidPosition(int row, int column)
    {
        if (Config.IsCilinder && column >= 0)
        {
            return row >= 0 && row < _board.Height;
        }
        return row >= 0 && row < _board.Height && column >= 0 && column < _board.Width;
    }

    public Board GetBoard() => _board;
}