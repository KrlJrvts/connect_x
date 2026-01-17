namespace GameLib;

public interface IGameStateRepository
{
    void Save(GameStateDto gameStateDto);
    GameStateDto? Load(string name);
    List<GameStateDto> LoadAll();
    
    void Delete(string name);

}