// MenuLib/MenuRoot.cs

namespace MenuLib;

using GameLib;

public class MenuRoot
{
    private readonly MenuContext _ctx;
    private readonly MenuLoadAndDelete _loadAndDelete;
    private readonly MenuGamePlay _gamePlay;

    public MenuRoot(MenuContext? ctx = null)
    {
        _ctx = ctx ?? new MenuContext();
        _loadAndDelete = new MenuLoadAndDelete(_ctx);
        _gamePlay = new MenuGamePlay(_ctx);
    }

    public MenuBuilder CreateMainMenu()
    {
        var mainMenu = new MenuBuilder("Main Menu");
        var newGameMenu = new MenuBuilder("New Game");
        var loadGameMenu = new MenuBuilder("Load Game");
        var settingsMenu = new MenuBuilder("Settings");
        var presetMenu = new MenuBuilder("Preset Modes");
        var customMenu = new MenuBuilder("Custom Game Setup");
        var opponentMenu = new MenuBuilder("Opponents Selection");
        var themeMenu = new MenuBuilder("Theme / Colors");
        var themeCustom = new MenuBuilder("Theme - Custom");

        // --- Opponent selection ---
        opponentMenu.AddMenuItem(
        [
            new MenuItem
            {
                Key = "1",
                Label = "Meatbag vs Meatbag",
                OnSelect = () =>
                {
                    _gamePlay.StartGame("h_vs_h");
                    return mainMenu.Run();
                }
            },
            new MenuItem
            {
                Key = "2",
                Label = "Meatbag vs AI",
                OnSelect = () =>
                {
                    _gamePlay.StartGame("h_vs_ai");
                    return mainMenu.Run();
                }
            },
            new MenuItem
            {
                Key = "3",
                Label = "AI vs AI",
                OnSelect = () =>
                {
                    _gamePlay.StartGame("ai_vs_ai");
                    return mainMenu.Run();
                }
            },
            MenuHelpers.Return(presetMenu),
            MenuHelpers.ReturnToMain(mainMenu),
            MenuHelpers.Exit()
        ]);

        // --- Preset modes ---
        presetMenu.AddMenuItem(
        [
            new MenuItem
            {
                Key = "1",
                Label = "Classic - 7x6, 4 to win",
                OnSelect = () =>
                {
                    _ctx.SelectedGameConfig = GameConfig.CreateGameConfig(7, 6, 4, false, "Classic - 7x6, 4 to win");
                    opponentMenu.Title = $"Oponents for {_ctx.SelectedGameConfig.Name}";
                    return opponentMenu.Run();
                }
            },
            new MenuItem
            {
                Key = "2",
                Label = "Big - 10x10, 5 to win",
                OnSelect = () =>
                {
                    _ctx.SelectedGameConfig = GameConfig.CreateGameConfig(10, 10, 5, false, "Big - 10x10, 5 to win");
                    opponentMenu.Title = $"Oponents for {_ctx.SelectedGameConfig.Name}";
                    return opponentMenu.Run();
                }
            },
            new MenuItem
            {
                Key = "3",
                Label = "Mini - 5x5, 3 to win",
                OnSelect = () =>
                {
                    _ctx.SelectedGameConfig = GameConfig.CreateGameConfig(5, 5, 3, false, "Mini - 5x5, 3 to win");
                    opponentMenu.Title = $"Oponents for {_ctx.SelectedGameConfig.Name}";
                    return opponentMenu.Run();
                }
            },
            new MenuItem
            {
                Key = "4",
                Label = "Cylindrical - 7x6, 4 to win",
                OnSelect = () =>
                {
                    _ctx.SelectedGameConfig = GameConfig.CreateGameConfig(7, 6, 4, true, "Cylindrical - 7x6, 4 to win");
                    opponentMenu.Title = $"Oponents for {_ctx.SelectedGameConfig.Name}";
                    return opponentMenu.Run();
                }
            },
            MenuHelpers.Return(newGameMenu),
            MenuHelpers.ReturnToMain(mainMenu),
            MenuHelpers.Exit()
        ]);

        // --- Custom setup ---
        customMenu.AddMenuItem(
        [
            new MenuItem
            {
                Key = "1",
                Label = "Create custom game",
                OnSelect = () =>
                {
                    Console.Clear();
                    Console.WriteLine("Custom Game Setup");
                    Console.WriteLine("------------------");

                    int rows = AskIntInRange("Enter board height (rows) [4..20]: ", 4, 20);
                    int cols = AskIntInRange("Enter board width (columns) [4..20]: ", 4, 20);
                    bool isCyl = AskYesNo("Cylindrical board? (y/n): ");

                    int maxWin = Math.Min(rows, cols);
                    int win = AskIntInRange($"Enter winning condition [3..{maxWin}]: ", 3, maxWin);

                    string name = $"Custom - {cols}x{rows}, {win} to win" + (isCyl ? " (cylindrical)" : "");
                    _ctx.SelectedGameConfig = GameConfig.CreateGameConfig(rows, cols, win, isCyl, name);

                    // Hand off to the existing Opponent menu so you reuse it
                    return opponentMenu.Run();
                }
            },
            MenuHelpers.Return(newGameMenu),
            MenuHelpers.ReturnToMain(mainMenu),
            MenuHelpers.Exit()
        ]);

        // --- New Game ---
        newGameMenu.AddMenuItem(
        [
            new MenuItem { Key = "1", Label = "Preset", OnSelect = () => presetMenu.Run() },
            new MenuItem { Key = "2", Label = "Custom", OnSelect = () => customMenu.Run() },
            MenuHelpers.Return(mainMenu),
            MenuHelpers.Exit()
        ]);

        // --- Load Game ---
        loadGameMenu.AddMenuItem(
        [
            new MenuItem
            {
                Key = "1",
                Label = "Pick saved game",
                OnSelect = () => _loadAndDelete.ShowPickSavedGame(loadGameMenu, mainMenu)
            },
            new MenuItem
            {
                Key = "2",
                Label = "Delete saved game",
                OnSelect = () => _loadAndDelete.ShowDeleteSavedGame(loadGameMenu, mainMenu)
            },
            MenuHelpers.Return(mainMenu),
            MenuHelpers.Exit()
        ]);

        // --- Theme custom ---
        themeCustom.AddMenuItem(
        [
            new MenuItem { Key = "1", Label = "P1" },
            new MenuItem { Key = "2", Label = "P2" },
            MenuHelpers.Return(themeMenu),
            MenuHelpers.ReturnToMain(mainMenu),
            MenuHelpers.Exit()
        ]);

        // --- Theme menu ---
        themeMenu.AddMenuItem(
        [
            new MenuItem { Key = "1", Label = "Default" },
            new MenuItem { Key = "2", Label = "High viz" },
            new MenuItem { Key = "3", Label = "Custom", OnSelect = () => themeCustom.Run() },
            MenuHelpers.Return(settingsMenu),
            MenuHelpers.ReturnToMain(mainMenu),
            MenuHelpers.Exit()
        ]);

        // --- Settings ---
        settingsMenu.AddMenuItem(
        [
            new MenuItem { Key = "1", Label = "Sound: On/Off (TODO toggle)" },
            new MenuItem { Key = "2", Label = "Theme / Colors", OnSelect = () => themeMenu.Run() },
            new MenuItem { Key = "3", Label = "Language (TODO)" },
            MenuHelpers.Return(mainMenu),
            MenuHelpers.Exit()
        ]);

        // --- Main Menu ---
        mainMenu.AddMenuItem(
        [
            new MenuItem { Key = "1", Label = "New Game", OnSelect = () => newGameMenu.Run() },
            new MenuItem { Key = "2", Label = "Load Game", OnSelect = () => loadGameMenu.Run() },
            new MenuItem { Key = "3", Label = "Settings", OnSelect = () => settingsMenu.Run() },
            MenuHelpers.Exit()
        ]);

        return mainMenu;
    }


    int AskIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine()?.Trim();
            if (int.TryParse(raw, out int value) && value >= min && value <= max)
                return value;

            Console.WriteLine($"Invalid input. Enter a number between {min} and {max}.");
            Console.WriteLine("Press any key to try again...");
            Console.ReadKey(true);
        }
    }

    bool AskYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (s == "y" || s == "yes") return true;
            if (s == "n" || s == "no") return false;

            Console.WriteLine("Please enter 'y' or 'n'.");
            Console.WriteLine("Press any key to try again...");
            Console.ReadKey(true);
        }
    }
}