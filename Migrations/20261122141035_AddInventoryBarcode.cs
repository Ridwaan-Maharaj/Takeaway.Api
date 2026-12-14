using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Takeaway.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryBarcode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Barcode",
                table: "inventory_items",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_inventory_items_Barcode",
                table: "inventory_items",
                column: "Barcode",
                unique: true,
                filter: "[Barcode] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_inventory_items_Barcode",
                table: "inventory_items");

            migrationBuilder.DropColumn(
                name: "Barcode",
                table: "inventory_items");
        }
    }
}
