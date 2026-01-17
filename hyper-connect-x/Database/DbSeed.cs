namespace Database;

public class DbSeed
{
    public static void DefaultGameConfigs(ConnectXDbContext dbContext)
    {
        dbContext.Database.EnsureCreated();
        
        if(!dbContext.GameConfigEntities.Any())
            dbContext.GameConfigEntities.AddRange(
                new GameConfigEntity { Name = "Classic - 7x6, 4 to win", Rows = 6, Columns = 7, WinningSequence = 4, IsCylindrical = false, IsPreset = true },
                new GameConfigEntity { Name = "Big - 10x10, 5 to win", Rows = 10, Columns = 10, WinningSequence = 5, IsCylindrical = false, IsPreset = true },
                new GameConfigEntity { Name = "Mini - 5x5, 3 to win", Rows = 5, Columns = 5, WinningSequence = 3, IsCylindrical = false, IsPreset = true },
                new GameConfigEntity { Name = "Cylindrical - 7x6, 4 to win", Rows = 6, Columns = 7, WinningSequence = 4, IsCylindrical = true, IsPreset = true }
            );
        dbContext.SaveChanges();
    }
}