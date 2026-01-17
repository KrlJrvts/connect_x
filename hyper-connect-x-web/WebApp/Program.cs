using System.IO;
using Database;                 // ConnectXDbContext + DbSeed
using GameLib;                  // IGameStateRepository, EfGameStateRepository
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Build absolute path to the shared console DB (relative to project folder)
var contentRoot = builder.Environment.ContentRootPath; // .../hyper-connect-x-web/WebApp
var dbPath = Path.GetFullPath(Path.Combine(
    contentRoot,
    "..", "..",                   
    "hyper-connect-x",
    "ConsoleApp",
    "connectx.db"));

// Ensure the directory for the DB exists (it does in this repo, but safe to keep)
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

builder.Services.AddDbContext<ConnectXDbContext>(options =>
{
    options.UseSqlite($"Data Source={dbPath}");
});

builder.Services.AddScoped<IGameStateRepository, EfGameStateRepository>();

var app = builder.Build();

// Ensure DB exists and seed presets (won’t clobber existing data)
using (var scope = app.Services.CreateScope())
{
    var gameDb = scope.ServiceProvider.GetRequiredService<ConnectXDbContext>();
    await gameDb.Database.EnsureCreatedAsync();
    DbSeed.DefaultGameConfigs(gameDb);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
await app.RunAsync();