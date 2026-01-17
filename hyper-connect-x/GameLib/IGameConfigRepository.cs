
namespace GameLib;

public interface IGameConfigRepository
{
    void Save(GameConfig gameConfig);
    GameConfig? Load(string name);
    List<GameConfig> LoadAll();
    void Delete(string name);
}