using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GHARpe.Api.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCountryColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Country",
                table: "Jobs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "Jobs",
                type: "TEXT",
                maxLength: 100,
                nullable: true);
        }
    }
}
