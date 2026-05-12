using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZenitApp.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCompletedToday : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedToday",
                table: "Habits");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CompletedToday",
                table: "Habits",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
