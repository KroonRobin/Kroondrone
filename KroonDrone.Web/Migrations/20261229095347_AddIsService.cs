using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KroonDrone.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddIsService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsService",
                table: "Posts",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsService",
                table: "Posts");
        }
    }
}
