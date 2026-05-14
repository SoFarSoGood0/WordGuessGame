using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WordGuessGame.Migrations;

[Migration("20260514220000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "words",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Text = table.Column<string>(type: "TEXT", nullable: false),
                Difficulty = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_words", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "leaderboard_entries",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Username = table.Column<string>(type: "TEXT", nullable: false),
                TotalScore = table.Column<int>(type: "INTEGER", nullable: false),
                DateAchieved = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_leaderboard_entries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "games",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                WordId = table.Column<int>(type: "INTEGER", nullable: false),
                CorrectLetters = table.Column<string>(type: "TEXT", nullable: false),
                WrongLetters = table.Column<string>(type: "TEXT", nullable: false),
                WordsGuessedCount = table.Column<int>(type: "INTEGER", nullable: false),
                TotalScore = table.Column<int>(type: "INTEGER", nullable: false),
                DifficultyLevel = table.Column<int>(type: "INTEGER", nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false),
                VisitedWordIds = table.Column<string>(type: "TEXT", nullable: false),
                LivesLeft = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_games", x => x.Id);
                table.ForeignKey(
                    name: "FK_games_words_WordId",
                    column: x => x.WordId,
                    principalTable: "words",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_games_WordId",
            table: "games",
            column: "WordId");

        migrationBuilder.CreateIndex(
            name: "IX_words_Text",
            table: "words",
            column: "Text",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "leaderboard_entries");

        migrationBuilder.DropTable(
            name: "games");

        migrationBuilder.DropTable(
            name: "words");
    }
}
