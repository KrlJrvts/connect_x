namespace BoardLib;

public class Board
{
    private readonly int[,] _board;
    public int Width { get; }
    public int Height { get; }
    public bool IsCylindrical { get; }
    
    public Board(int width, int height, bool isCylindrical)
    {
        Width = width;
        Height = height;
        IsCylindrical = isCylindrical;
        _board = new int[Height, Width];
    }

    public bool CanPlacePices(int column)
    {
        // use >= for upper bound; columns are 0..Width-1
        if (column < 0 || column >= Width) return false;
        // check the top cell of the column is empty (row 0)
        return _board[0, column] == 0; // or: return GetPiece(0, column) == 0;
    }

    public int PlacePiece(int column, int player)
    {
        if (column < 0 || column >= Width) return -1;
        // drop from bottom to top
        for (int row = Height - 1; row >= 0; row--)
        {
            if (_board[row, column] == 0)
            {
                _board[row, column] = player;
                return row;
            }
        }
        return -1; // column full
    }
    
    public int GetPiece(int row, int column)
    {
        if(IsCylindrical)
        {
            column = ((column % Width) + Width) % Width;
        }

        if (row < 0 || row >= Height || column < 0 || column >= Width)
        {
            return -1;
        }

        return _board[row, column];
    }

    public bool IsFull()
    {
        for(int col = 0; col < Width; col++)
        {
            if(GetPiece(0, col) == 0) return false;
        }
        return true;
    }
}