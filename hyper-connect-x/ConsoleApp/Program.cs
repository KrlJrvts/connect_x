using MenuLib;
using Database;
using GameLib;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Hello, Connect X!");

var options = new DbContextOptionsBuilder<ConnectXDbContext>()
    .UseSqlite("Data Source=connectx.db")
    .Options;

using var db = new ConnectXDbContext(options);

await db.Database.EnsureCreatedAsync();

DbSeed.DefaultGameConfigs(db);

// inject EF repository
var root = new MenuRoot(new MenuContext(new EfGameStateRepository(db)));
var menu = root.CreateMainMenu();
menu.Run();



// create game board in game logic
// display game board
// inputs from user for game logic



Console.WriteLine("Bye bye...!");

await Task.Delay(TimeSpan.FromSeconds(5));
Console.Clear();
