using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hits.blazor.oop.dolgoviv.v8.Migrations
{
    /// <inheritdoc />
    public partial class AddUserOrderNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserOrderNumber",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserOrderNumber",
                table: "Orders");
        }
    }
}
