// GameLib/EfGameStateRepository.cs
namespace GameLib;

using PlayersLib;
using Database;
using Microsoft.EntityFrameworkCore;
using Utils;

public class EfGameStateRepository : IGameStateRepository
{
    private readonly ConnectXDbContext _db;

    public EfGameStateRepository(ConnectXDbContext db) => _db = db;

    public void Save(GameStateDto dto)
    {
        // 1) Ensure config exists or create it
        var config = _db.GameConfigEntities.FirstOrDefault(c => c.Name == dto.Config.Name);
        if (config is null)
        {
            config = new GameConfigEntity
            {
                Name = dto.Config.Name,
                Rows = dto.Config.Rows,
                Columns = dto.Config.Columns,
                WinningSequence = dto.Config.WinningSequence,
                IsCylindrical = dto.Config.IsCilinder
            };
            _db.GameConfigEntities.Add(config);
            _db.SaveChanges();
        }

        // 2) Load or create the GameState
        var gameState = _db.GameStateEntities
            .Include(s => s.PlayerEntities)
            .Include(s => s.Config)
            .FirstOrDefault(s => s.SaveName == dto.SaveName);

        var isNew = gameState is null;
        gameState ??= new GameStateEntity { SaveName = dto.SaveName };

        // 3) Update fields
        gameState.Config = config; // link to config (don't touch gameState.Id!)
        gameState.CurrentPlayerId = dto.CurrentPlayerId;
        gameState.IsGameOver = dto.IsGameOver;
        gameState.WinnerId = dto.WinnerId;
        gameState.BoardJson = JsonHelper.ToJson(dto.Board);

        // 4) Replace players
        if (gameState.PlayerEntities.Count > 0)
        {
            _db.PlayerEntities.RemoveRange(gameState.PlayerEntities);
            gameState.PlayerEntities.Clear();
        }

        foreach (var p in dto.Players)
        {
            gameState.PlayerEntities.Add(new PlayerEntity
            {
                GameState = gameState,
                Index = p.Id,                                   // 1..N used by board values
                Name = p.Name,
                Color = (int)p.Color,                           // ConsoleColor -> int
                Symbol = p.Symbol == '\0' ? "" : p.Symbol.ToString(), // char -> string
                IsAi = p.IsAi
            });
        }

        // 5) Add new or update existing
        if (isNew) _db.GameStateEntities.Add(gameState);

        _db.SaveChanges();
    }

    public GameStateDto? Load(string saveName)
    {
        var state = _db.GameStateEntities
            .Include(s => s.Config)
            .Include(s => s.PlayerEntities)
            .FirstOrDefault(s => s.SaveName == saveName);

        return state is null ? null : ToDto(state);
    }

    public List<GameStateDto> LoadAll()
    {
        var list = _db.GameStateEntities
            .Include(s => s.Config)
            .Include(s => s.PlayerEntities)
            .ToList();

        return list.Select(ToDto).ToList(); // ToDto returns non-null
    }

    public void Delete(string name)
    {
        var state = _db.GameStateEntities
            .Include(s => s.PlayerEntities)
            .FirstOrDefault(s => s.SaveName == name);

        if (state != null)
        {
            _db.PlayerEntities.RemoveRange(state.PlayerEntities);
            _db.GameStateEntities.Remove(state);
            _db.SaveChanges();
        }
    }

    private static GameStateDto ToDto(GameStateEntity state)
    {
        // map EF config -> GameLib config
        var config = new GameConfig
        {
            Name = state.Config.Name,
            Rows = state.Config.Rows,
            Columns = state.Config.Columns,
            WinningSequence = state.Config.WinningSequence,
            IsCilinder = state.Config.IsCylindrical
        };

        // map EF players -> PlayersLib.Player[]
        var players = state.PlayerEntities
            .OrderBy(p => p.Index)
            .Select(p => new Player(
                p.Index,
                p.Name,
                (ConsoleColor)p.Color,
                string.IsNullOrEmpty(p.Symbol) ? '\0' : p.Symbol[0],
                p.IsAi))
            .ToArray();

        // board JSON is stored as TEXT in DB (see DbContext mapping) → deserialize back
        var board = JsonHelper.FromJson<int[][]>(state.BoardJson) ?? Array.Empty<int[]>();

        return new GameStateDto
        {
            SaveName = state.SaveName,
            Config = config,
            Players = players,
            Board = board,
            CurrentPlayerId = state.CurrentPlayerId,
            IsGameOver = state.IsGameOver,
            WinnerId = state.WinnerId
        };
    }
}
