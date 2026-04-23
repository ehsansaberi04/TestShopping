using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestShopping.Migrations
{
    /// <inheritdoc />
    public partial class makevaluepublic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Value",
                table: "ProductAttributes",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Value",
                table: "ProductAttributes");
        }
    }
}
