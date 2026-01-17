### Hyper Connect X — Console and Web Solutions

A modern, extensible “Connect X” (generalized Connect Four) game implemented in C#/.NET with two front‑ends:
- `hyper-connect-x`: a modular console application with reusable libraries
- `hyper-connect-x-web`: an ASP.NET Core Razor Pages web application with Identity

This README is beginner‑friendly and explains how to run both apps, what every folder does, and how the parts fit together.

---

### Key Features
- Configurable board size: any `rows` × `columns`
- Configurable win length: `WinningSequence`
- Optional cylindrical board (horizontal wrap)
- Human vs Human or Human vs AI (Minimax)
- Save/Load games via SQLite (Entity Framework Core)
- Two UIs: console and web (Razor Pages + Identity)

---

### Quick Start
Prerequisites:
- .NET SDK 9 (or the version specified by the projects)

Clone/open the repository, then from the repository root:

- Build everything
  ```bash
  cd /Users/kaarel/RiderProjects/connect_x
  dotnet build hyper-connect-x/hyper-connect-x.sln
  dotnet build hyper-connect-x-web/hyper-connect-x-web.sln
  ```

- Run the console app
  ```bash
  dotnet run --project hyper-connect-x/ConsoleApp/ConsoleApp.csproj
  ```
  First run creates a local SQLite database file `hyper-connect-x/ConsoleApp/connectx.db` and seeds default configurations.

- Run the web app
  ```bash
  cd hyper-connect-x-web/WebApp
  dotnet run
  ```
  Open the URL printed to the console (e.g., `http://localhost:5001`).

  **Note:** If you encounter build errors, ensure dependencies are built first:
  ```bash
  cd ../../hyper-connect-x
  dotnet build Database/Database.csproj
  dotnet build GameLib/GameLib.csproj
  cd ../hyper-connect-x-web/WebApp
  dotnet build
  ```

---

### Repository Layout
- `hyper-connect-x` — Console solution and reusable libraries
    - `BoardLib` — board representation and rules
    - `GameLib` — core game logic, DTOs, AI, repositories
    - `Database` — EF Core context, entities, migrations, seeding
    - `MenuLib` — console menus
    - `PlayersLib` — player model
    - `ConsoleApp` — console entry point and SQLite DB file
    - `UI` — extra console UI helpers (if present)
    - `Utils` — shared utilities (if present)
- `hyper-connect-x-web` — Web solution (Razor Pages)
    - `WebApp` — ASP.NET Core project with Identity, Razor Pages UI, DI wiring
        - `Pages/Play.cshtml` — main gameplay page with interactive board
        - `Pages/NewGame/*` — game creation flow (preset/custom configurations)
        - `Pages/LoadGame/Index.cshtml` — saved game browser
        - `wwwroot/` — static assets (CSS, JS)

How the solutions relate:
- Both reuse the same domain logic from `hyper-connect-x/GameLib` and the same database model from `hyper-connect-x/Database`.
- The web app points to the console app’s SQLite game DB by default, so you can inspect or share saves easily.

---

### Running the Console App
1. Build: `dotnet build hyper-connect-x/hyper-connect-x.sln`
2. Run: `dotnet run --project hyper-connect-x/ConsoleApp/ConsoleApp.csproj`

On first run:
- Creates `hyper-connect-x/ConsoleApp/connectx.db`
- Ensures schema exists and seeds default game configurations
- Opens a simple menu-driven UI to start, save, load, and play games

What `ConsoleApp/Program.cs` does:
```csharp
var options = new DbContextOptionsBuilder<ConnectXDbContext>()
    .UseSqlite("Data Source=connectx.db")
    .Options;
using var db = new ConnectXDbContext(options);
await db.Database.EnsureCreatedAsync();
DbSeed.DefaultGameConfigs(db);
var root = new MenuRoot(new MenuContext(new EfGameStateRepository(db)));
root.CreateMainMenu().Run();
```

---

### Running the Web App
1. Build: `dotnet build hyper-connect-x-web/hyper-connect-x-web.sln`
2. Run: `cd hyper-connect-x-web/WebApp && dotnet run`
3. Open the printed URL (e.g., `http://localhost:5001`) in your browser.

Features:
- **New Game**: Choose from preset configurations (Connect 4, 5-in-a-row, etc.) or create custom board sizes
- **Player Setup**: Configure Human vs Human, Human vs AI, or AI vs AI matches
- **Live Gameplay**: Interactive board with click-to-place mechanics and visual feedback for last move
- **AI Opponent**: Minimax algorithm with adaptive depth based on board size (smaller boards = deeper search)
- **Save/Load**: All games are automatically saved and can be resumed from the Load Game menu
- **Identity Support**: User authentication system (optional, can be extended)

Notes:
- Identity (user accounts) uses SQLite at `hyper-connect-x-web/WebApp/app.db`.
- Game state uses the SQLite DB file at `../../hyper-connect-x/ConsoleApp/connectx.db` (relative to `WebApp`). This is configured in `WebApp/Program.cs`.
- On startup the web app seeds default game configurations into the game DB.
- The web UI auto-refreshes when it's the AI's turn to maintain game flow.

---

### Project by Project: What Each Part Does

#### BoardLib
- `Board.cs`
    - Grid model backed by `int[,]` where `0` means empty and `>0` is a player ID
    - Properties: `Width`, `Height`, `IsCylindrical`
    - Methods:
        - `CanPlacePices(int column)` — checks if a piece can be dropped into a column
        - `PlacePiece(int column, int player)` — drops a piece from top to bottom, returns row index or `-1` if column is full
        - `GetPiece(int row, int column)` — safe read; wraps columns horizontally when `IsCylindrical` is true
        - `IsFull()` — true if no more moves can be made

#### GameLib
- `GameBrain.cs`
    - Orchestrates game rules and flow:
        - Tracks `GameConfig`, `Player[]`, active player, game over state, and winner ID
        - `CanMakeMove(int column)`, `MakeMove(int column)` — validates and applies moves, switches turns, detects win/draw
        - Win detection via directional counting with proper handling for cylindrical boards
        - `ExportGameState(string saveName)` and `ImportGameState(GameStateDto)` — serialization for persistence
        - `GetBoard()` — exposes the underlying `Board`
- `GameConfig.cs`
    - Rules for a game: `Rows`, `Columns`, `WinningSequence`, `IsCilinder` (cylindrical), `Name`
    - Factory helper `CreateGameConfig(...)`
- `MinMaxAI.cs`
    - Minimax-based AI to choose a column; search depth adapts to board size in the web UI
- `GameStateDto.cs`
    - Serializable snapshot for saving/loading games
- `IGameStateRepository.cs`, `EfGameStateRepository.cs` (and/or `GameStateRepository.cs`)
    - Abstractions and EF Core-backed implementation for persistence

#### Database
- `ConnectXDbContext.cs`
    - EF Core context with `DbSet<GameConfigEntity>`, `DbSet<GameStateEntity>`, `DbSet<PlayerEntity>`
    - Unique indices: `GameConfigEntity.Name`, `GameStateEntity.SaveName`
    - Stores `GameStateEntity.BoardJson` as `TEXT`
- `DbSeed.cs`
    - Inserts default `GameConfigEntity` presets on startup
- `GameConfigEntity.cs`, `GameStateEntity.cs`, `PlayerEntity.cs`
    - Database entities
- `Migrations/`
    - EF Core migrations for schema evolution

#### PlayersLib
- `Player.cs`
    - Simple model for a player (e.g., `Id`, `Name`, `IsAi`)

#### MenuLib (Console UI)
- `MenuRoot.cs` — builds the main menu and navigation
- `MenuGamePlay.cs` — runs the in-console game loop and interactions
- `MenuLoadAndDelete.cs` — list/load/delete saved games
- `MenuBuilder.cs`, `MenuContext.cs`, `MenuItem.cs`, `MenuHelpers.cs` — menu utilities

#### WebApp (Razor Pages)
- `Program.cs`
    - Registers:
        - Razor Pages
        - Identity with SQLite at `app.db` (`ApplicationDbContext`)
        - Game DB via `ConnectXDbContext` using `../../hyper-connect-x/ConsoleApp/connectx.db`
        - DI for `IGameStateRepository` → `EfGameStateRepository`
    - Seeds default game configs on startup
- `Pages/Play.cshtml` and `Pages/Play.cshtml.cs`
    - Main gameplay UI: renders the board, handles clicks, animates last move, drives AI turns
    - Key flow in `Play.cshtml.cs`:
      ```csharp
      // OnGet: load state and, if AI’s turn, make ONE AI move
      var state = _repo.Load(id);
      Brain = GameBrain.ImportGameState(state);
      if (!Brain.IsGameOver && Brain.CurrentPlayer.IsAi) { MakeOneAiMove(id); }
  
      // OnPostMove: human move
      var (row, gameOver, winnerId) = Brain.MakeMove(col);
      _repo.Save(Brain.ExportGameState(id));
      return RedirectToPage("Play", new { id = id, lastRow = row, lastCol = col });
  
      // AI move selection
      var ai = new MinimaxAI(depth);
      int column = ai.ChooseMove(Brain);
      var (row, gameOver, winnerId) = Brain.MakeMove(column);
      _repo.Save(Brain.ExportGameState(id));
      ```
- `Pages/NewGame/*` — start a new game from presets or custom config
- `Pages/LoadGame/Index.cshtml` — list and load saved games
- `Pages/Shared/_Layout.cshtml` — common layout, scripts, styles
- `wwwroot/` — static files (CSS/JS)

---

### How the Game Works
- Board representation: `BoardLib.Board` manages placements in a column and tracks occupancy.
- Cylindrical boards: when `IsCilinder`/`IsCylindrical` is true, horizontal and diagonal checks wrap across left/right edges.
- Turn flow: `GameBrain.MakeMove(column)` places a piece, checks for win/draw, then advances the current player.
- AI: `MinMaxAI` evaluates future states at a configurable depth and returns the chosen column.

---

### Database and Persistence
- Storage: SQLite, modeled with EF Core via `ConnectXDbContext`.
- Entities: game configurations, game states (including the board as JSON), and players.
- Seeding: `DbSeed.DefaultGameConfigs(db)` inserts default presets on startup for both console and web apps.
- Save/Load: `GameStateDto` serializes the board, players, whose turn it is, and status flags.

---

### Common Tasks
- **Build solutions**
  ```bash
  dotnet build hyper-connect-x/hyper-connect-x.sln
  dotnet build hyper-connect-x-web/hyper-connect-x-web.sln
  ```
- **Run console app**
  ```bash
  dotnet run --project hyper-connect-x/ConsoleApp/ConsoleApp.csproj
  ```
- **Run web app**
  ```bash
  cd hyper-connect-x-web/WebApp
  dotnet run
  ```
  Then navigate to `http://localhost:5001`

- **Clean build (if you have issues)**
  ```bash
  dotnet clean hyper-connect-x/hyper-connect-x.sln
  dotnet clean hyper-connect-x-web/hyper-connect-x-web.sln
  dotnet build hyper-connect-x/hyper-connect-x.sln
  dotnet build hyper-connect-x-web/hyper-connect-x-web.sln
  ```
- **Reset databases (dev only)**
  ```bash
  rm hyper-connect-x/ConsoleApp/connectx.db*
  rm hyper-connect-x-web/WebApp/app.db*
  # Rerun the apps to recreate and seed
  ```

---

### Troubleshooting
- **Build errors: "The type or namespace name 'Database' could not be found"**
    - The WebApp project references projects from `hyper-connect-x`. Build those dependencies first:
      ```bash
      cd hyper-connect-x
      dotnet build Database/Database.csproj
      dotnet build GameLib/GameLib.csproj
      cd ../hyper-connect-x-web/WebApp
      dotnet build
      ```
- **Web can't find the game DB**
    - Ensure `hyper-connect-x/ConsoleApp/connectx.db` exists. Either run the console app once or the web app will create it automatically on first run.
- **EF Core migration/schema issues during development**
    - Delete the local `*.db` files and rerun the apps to recreate/seed:
      ```bash
      rm hyper-connect-x/ConsoleApp/connectx.db
      rm hyper-connect-x-web/WebApp/app.db
      ```
- **Clicks don't make moves in the web UI**
    - Human moves are ignored while it's the AI's turn. The page will auto-refresh when AI completes its move.
    - Ensure the current player isn't marked as AI in the saved state.
- **Performance on very large boards**
    - The web app adapts Minimax depth by board size (≤30 cells: depth 12, ≤56 cells: depth 8, else: depth 6).
    - For custom large boards, reduce depth in `Play.cshtml.cs:75` if needed.

---

### Extending the Game
- Add a new AI
    - Create a class in `GameLib` with a `ChooseMove(GameBrain brain)` method.
    - Instantiate it in the UI layer (console or web) or wire up via DI.
- Add new presets
    - Extend `DbSeed.DefaultGameConfigs` with more `GameConfigEntity` items.
- Change how games are stored
    - Implement `IGameStateRepository` for a different data store (file system, cloud DB, etc.).
- New front‑ends
    - Reuse `GameLib` and `Database` from `hyper-connect-x` to build WPF, MAUI, or Blazor UIs.

---

### FAQ
- What does “Connect X” mean?
    - It generalizes Connect Four so you can choose any winning length (`WinningSequence`).
- What is a cylindrical board?
    - Left and right edges are connected; horizontal/diagonal checks wrap around.
- Can I play Human vs Human?
    - Yes. Configure both players as humans (non‑AI) in the UI/state.

---

### Glossary
- `Rows`, `Columns` — board dimensions
- `WinningSequence` — how many in a row to win
- `IsCilinder`/`IsCylindrical` — whether the board wraps horizontally
- `Player.Id` — numeric ID used on the grid
- `GameBrain` — rule engine that applies moves and detects wins
- `MinimaxAI` — algorithm used by the AI to choose moves

---

### License and Contributions
This project is educational/student‑focused. If you plan to contribute, please:
- Keep core logic UI‑agnostic in `GameLib`
- Add features behind interfaces (e.g., `IGameStateRepository`) and implement adapters (EF, files, etc.)
- Add or adjust presets via `DbSeed`

Consider adding screenshots and badges to this README to improve discoverability and onboarding. 