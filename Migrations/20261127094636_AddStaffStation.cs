using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Takeaway.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffStation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Station",
                table: "staff",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Station",
                table: "staff");
        }
    }
}
