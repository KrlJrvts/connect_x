using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Database.Migrations
{
    /// <inheritdoc />
    public partial class AddIsPresetToGameConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GameConfigEntities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Rows = table.Column<int>(type: "INTEGER", nullable: false),
                    Columns = table.Column<int>(type: "INTEGER", nullable: false),
                    WinningSequence = table.Column<int>(type: "INTEGER", nullable: false),
                    IsCylindrical = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsPreset = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameConfigEntities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GameStateEntities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SaveName = table.Column<string>(type: "TEXT", nullable: false),
                    GameConfigId = table.Column<int>(type: "INTEGER", nullable: false),
                    ConfigId = table.Column<int>(type: "INTEGER", nullable: false),
                    CurrentPlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsGameOver = table.Column<bool>(type: "INTEGER", nullable: false),
                    WinnerId = table.Column<int>(type: "INTEGER", nullable: false),
                    BoardJson = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameStateEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GameStateEntities_GameConfigEntities_ConfigId",
                        column: x => x.ConfigId,
                        principalTable: "GameConfigEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlayerEntities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GameStateId = table.Column<int>(type: "INTEGER", nullable: false),
                    Index = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Color = table.Column<int>(type: "INTEGER", nullable: false),
                    Symbol = table.Column<string>(type: "TEXT", nullable: false),
                    IsAi = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerEntities_GameStateEntities_GameStateId",
                        column: x => x.GameStateId,
                        principalTable: "GameStateEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GameConfigEntities_Name",
                table: "GameConfigEntities",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GameStateEntities_ConfigId",
                table: "GameStateEntities",
                column: "ConfigId");

            migrationBuilder.CreateIndex(
                name: "IX_GameStateEntities_SaveName",
                table: "GameStateEntities",
                column: "SaveName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlayerEntities_GameStateId",
                table: "PlayerEntities",
                column: "GameStateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlayerEntities");

            migrationBuilder.DropTable(
                name: "GameStateEntities");

            migrationBuilder.DropTable(
                name: "GameConfigEntities");
        }
    }
}
