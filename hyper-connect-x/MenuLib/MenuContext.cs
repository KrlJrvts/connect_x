namespace MenuLib;

using GameLib;


public class MenuContext
{
    // Shared state the menus need
    public GameConfig? SelectedGameConfig { get; set; } = null!;

    // Use the interface so we can swap implementations
    public IGameStateRepository StateRepository { get; }

    // Default: file-based repository
    public MenuContext() : this(new GameStateRepository()) { }

    // DI-friendly: allow passing EF/file repo
    public MenuContext(IGameStateRepository stateRepository)
    {
        StateRepository = stateRepository;
    }
}
