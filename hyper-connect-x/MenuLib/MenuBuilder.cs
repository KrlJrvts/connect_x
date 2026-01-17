namespace MenuLib;

public class MenuBuilder
{
    private List<MenuItem> MenuItems { get; set; } = new();
    public string Title { get; set; }

    public MenuBuilder(string title = "")
    {
        Title = title;
    }

    public void AddMenuItem(List<MenuItem> items)
    {
        foreach (var item in items)
            MenuItems.Add(item);
    }

    public bool Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine(Title);
            DisplayMenu();
            Console.Write("Enter your choice: ");

            var userInput = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(userInput))
            {
                ShowInvalid("Invalid input");
                continue;
            }

            var choice = MenuItems.FirstOrDefault(i =>
                string.Equals(i.Key, userInput, StringComparison.OrdinalIgnoreCase));

            if (choice == null)
            {
                ShowInvalid("Invalid option");
                continue;
            }

            if (choice.Label!.Equals("Exit", StringComparison.OrdinalIgnoreCase))
            {
                return true; // bubble "exit chosen" up to Program.cs
            }

            // if submenu returns true (exit), bubble that up too
            if (choice.OnSelect?.Invoke() == true)
                return true;
        }
    }


    private static void ShowInvalid(string message)
    {
        Console.WriteLine($"{message}. Press any key to try again...");
        Console.ReadKey(true);
    }



    private void DisplayMenu()
    {
        foreach (var item in MenuItems)
        {
            Console.WriteLine(item);
        }
    }
}