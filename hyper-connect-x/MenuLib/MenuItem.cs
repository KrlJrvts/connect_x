namespace MenuLib;

// isolated element of the menu
public class MenuItem
{
    public string Key { get; set; } = null!; // "ilusam" oleks kasutada tühja stringi
    public string Label { get; set; } = null!; // "ilusam" oleks kasutada tühja stringi
    public Func<string>? DynamicLabel { get; set; }
    public Func<bool>? OnSelect { get; set; }

    // parameterless constructor for object initializers
    public MenuItem()
    {
    }

    public override string ToString()
    {
        var text = DynamicLabel?.Invoke() ?? Label;
        return $"{Key}) {text}";
    }
}