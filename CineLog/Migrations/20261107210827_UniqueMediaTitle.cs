using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineLog.Migrations
{
    /// <inheritdoc />
    public partial class UniqueMediaTitle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_MediaItems_Title_ReleaseYear",
                table: "MediaItems",
                columns: new[] { "Title", "ReleaseYear" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MediaItems_Title_ReleaseYear",
                table: "MediaItems");
        }
    }
}
