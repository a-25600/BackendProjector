using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projector.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPollArticleScope : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ArticleId",
                table: "Polls",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Polls",
                keyColumn: "Id",
                keyValue: 1,
                column: "ArticleId",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArticleId",
                table: "Polls");
        }
    }
}
