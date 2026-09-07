using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SnakeArena.Infrastructure.Persistence.Migrations
{
  /// <inheritdoc />
  public partial class InitialCreate : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.AlterDatabase()
        .Annotation("MySql:CharSet", "utf8mb4");

      migrationBuilder.CreateTable(
        name: "Players",
        columns: table => new
        {
          Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
          DisplayName = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
            .Annotation("MySql:CharSet", "utf8mb4"),
          HighestScore = table.Column<int>(type: "int", nullable: false),
          TotalMatches = table.Column<int>(type: "int", nullable: false),
          CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_Players", x => x.Id);
        })
        .Annotation("MySql:CharSet", "utf8mb4");

      migrationBuilder.CreateIndex(
        name: "IX_Players_DisplayName",
        table: "Players",
        column: "DisplayName",
        unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
        name: "Players");
    }
  }
}
