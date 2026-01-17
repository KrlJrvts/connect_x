using Utils;

namespace GameLib;
public class GameStateRepository : IGameStateRepository
{
    private const string Folder = "Saves";

    public void Save(GameStateDto gameStateDto)
    {
        var cleanName = JsonFileStorage.CleanFileName(gameStateDto.SaveName);
        JsonFileStorage.Save(Folder, cleanName, gameStateDto);
    }

    public GameStateDto? Load(string name)
    {
        var cleanName = JsonFileStorage.CleanFileName(name);
        return JsonFileStorage.Load<GameStateDto>(Folder, cleanName);
    }

    public List<GameStateDto> LoadAll()
    {
        return JsonFileStorage.LoadAll<GameStateDto>(Folder, "GameState");
    }

    public void Delete(string name)
    {
        var cleanName = JsonFileStorage.CleanFileName(name);
        JsonFileStorage.Delete(Folder, cleanName);
    }
}