// MenuLib/MenuHelpers.cs
namespace MenuLib;

public static class MenuHelpers
{
    public static MenuItem Return(MenuBuilder target) =>
        new() { Key = "r", Label = "Return", OnSelect = () => target.Run() };

    public static MenuItem ReturnToMain(MenuBuilder main) =>
        new() { Key = "m", Label = "Return to Main", OnSelect = () => main.Run() };

    public static MenuItem Exit() =>
        new() { Key = "x", Label = "Exit" };
}