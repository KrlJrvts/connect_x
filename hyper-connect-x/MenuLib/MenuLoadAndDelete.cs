namespace MenuLib;

using GameLib;
using UI;

public class MenuLoadAndDelete
{
    private readonly MenuContext _ctx;

    public MenuLoadAndDelete(MenuContext ctx)
    {
        _ctx = ctx;
    }

    // Focused "Pick saved game" screen (lists saves + r/m/x)
    public bool ShowPickSavedGame(MenuBuilder loadGameMenu, MenuBuilder mainMenu)
    {
        while (true)
        {
            Console.Clear();
            var saves = _ctx.StateRepository.LoadAll();

            var pickMenu = new MenuBuilder("Pick saved game");

            if (saves.Count == 0)
            {
                Console.WriteLine("No saves found.");
                Console.WriteLine();

                pickMenu.AddMenuItem(new List<MenuItem>
                {
                    MenuHelpers.Return(loadGameMenu),
                    MenuHelpers.ReturnToMain(mainMenu),
                    MenuHelpers.Exit()
                });

                return pickMenu.Run();
            }

            // Add a numeric item for each save
            for (int i = 0; i < saves.Count; i++)
            {
                var idx = i; // capture
                var label = $"{saves[idx].SaveName} ({saves[idx].Config.Name})";

                pickMenu.AddMenuItem(new List<MenuItem>
                {
                    new MenuItem
                    {
                        Key = (idx + 1).ToString(),
                        Label = label,
                        OnSelect = () =>
                        {
                            var dto = _ctx.StateRepository.Load(saves[idx].SaveName);
                            if (dto == null)
                            {
                                Console.WriteLine("Save not found (it might have been deleted).");
                                Console.WriteLine("Press any key to continue...");
                                Console.ReadKey(true);
                                return false; // stay here
                            }

                            var brain = GameBrain.ImportGameState(dto);
                            var ui = new GameUI(brain, _ctx.StateRepository); // pass the injected repo
                            ui.PlayGame();

                            // After playing (q or game over) → go to Main Menu
                            return mainMenu.Run();
                        }
                    }
                });
            }

            pickMenu.AddMenuItem(new List<MenuItem>
            {
                MenuHelpers.Return(loadGameMenu),
                MenuHelpers.ReturnToMain(mainMenu),
                MenuHelpers.Exit()
            });

            return pickMenu.Run();
        }
    }

    // Delete screen (rebuilds after each deletion)
    public bool ShowDeleteSavedGame(MenuBuilder loadGameMenu, MenuBuilder mainMenu)
    {
        while (true)
        {
            Console.Clear();
            var saves = _ctx.StateRepository.LoadAll();

            var deleteMenu = new MenuBuilder("Delete saved game");

            if (saves.Count == 0)
            {
                Console.WriteLine("No saves found.");
                Console.WriteLine();
                deleteMenu.AddMenuItem(new List<MenuItem>
                {
                    MenuHelpers.Return(loadGameMenu),
                    MenuHelpers.ReturnToMain(mainMenu),
                    MenuHelpers.Exit()
                });
                return deleteMenu.Run();
            }

            var deletedSomething = false;

            for (int i = 0; i < saves.Count; i++)
            {
                var idx = i;
                var label = $"{saves[idx].SaveName} ({saves[idx].Config.Name})";

                deleteMenu.AddMenuItem(new List<MenuItem>
                {
                    new MenuItem
                    {
                        Key = (idx + 1).ToString(),
                        Label = label,
                        OnSelect = () =>
                        {
                            var name = saves[idx].SaveName;
                            _ctx.StateRepository.Delete(name);
                            Console.WriteLine($"Deleted '{name}'.");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey(true);

                            deletedSomething = true; // trigger refresh
                            return true;            // to new loop with new generation of saves
                        }
                    }
                });
            }

            deleteMenu.AddMenuItem(new List<MenuItem>
            {
                MenuHelpers.Return(loadGameMenu),
                MenuHelpers.ReturnToMain(mainMenu),
                MenuHelpers.Exit()
            });

            var result = deleteMenu.Run();
            if (deletedSomething) continue; // refresh the list
            return result;                  // return to caller
        }
    }
}
