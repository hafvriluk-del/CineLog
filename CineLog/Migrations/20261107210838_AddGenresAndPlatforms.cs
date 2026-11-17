using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineLog.Migrations
{
    /// <inheritdoc />
    public partial class AddGenresAndPlatforms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GenreId",
                table: "MediaItems",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PlatformId",
                table: "MediaItems",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Platforms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Url = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platforms", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MediaItems_GenreId",
                table: "MediaItems",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_MediaItems_PlatformId",
                table: "MediaItems",
                column: "PlatformId");

            migrationBuilder.AddForeignKey(
                name: "FK_MediaItems_Genres_GenreId",
                table: "MediaItems",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MediaItems_Platforms_PlatformId",
                table: "MediaItems",
                column: "PlatformId",
                principalTable: "Platforms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MediaItems_Genres_GenreId",
                table: "MediaItems");

            migrationBuilder.DropForeignKey(
                name: "FK_MediaItems_Platforms_PlatformId",
                table: "MediaItems");

            migrationBuilder.DropTable(
                name: "Genres");

            migrationBuilder.DropTable(
                name: "Platforms");

            migrationBuilder.DropIndex(
                name: "IX_MediaItems_GenreId",
                table: "MediaItems");

            migrationBuilder.DropIndex(
                name: "IX_MediaItems_PlatformId",
                table: "MediaItems");

            migrationBuilder.DropColumn(
                name: "GenreId",
                table: "MediaItems");

            migrationBuilder.DropColumn(
                name: "PlatformId",
                table: "MediaItems");
        }
    }
}
