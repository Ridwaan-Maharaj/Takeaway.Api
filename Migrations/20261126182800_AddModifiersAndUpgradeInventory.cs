using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Takeaway.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddModifiersAndUpgradeInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Unit",
                table: "inventory_items");

            migrationBuilder.RenameColumn(
                name: "QuantityOnHand",
                table: "inventory_items",
                newName: "SellingPrice");

            migrationBuilder.RenameColumn(
                name: "LowStockThreshold",
                table: "inventory_items",
                newName: "ReorderQuantity");

            migrationBuilder.AddColumn<string>(
                name: "SelectedModifiers",
                table: "order_items",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AvailableModifiers",
                table: "menu_items",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "inventory_items",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ItemNumber",
                table: "inventory_items",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "OpeningStock",
                table: "inventory_items",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PurchasePrice",
                table: "inventory_items",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "QuantityInStock",
                table: "inventory_items",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ReorderLevel",
                table: "inventory_items",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Supplier",
                table: "inventory_items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_items_ItemNumber",
                table: "inventory_items",
                column: "ItemNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_inventory_items_ItemNumber",
                table: "inventory_items");

            migrationBuilder.DropColumn(
                name: "SelectedModifiers",
                table: "order_items");

            migrationBuilder.DropColumn(
                name: "AvailableModifiers",
                table: "menu_items");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "inventory_items");

            migrationBuilder.DropColumn(
                name: "ItemNumber",
                table: "inventory_items");

            migrationBuilder.DropColumn(
                name: "OpeningStock",
                table: "inventory_items");

            migrationBuilder.DropColumn(
                name: "PurchasePrice",
                table: "inventory_items");

            migrationBuilder.DropColumn(
                name: "QuantityInStock",
                table: "inventory_items");

            migrationBuilder.DropColumn(
                name: "ReorderLevel",
                table: "inventory_items");

            migrationBuilder.DropColumn(
                name: "Supplier",
                table: "inventory_items");

            migrationBuilder.RenameColumn(
                name: "SellingPrice",
                table: "inventory_items",
                newName: "QuantityOnHand");

            migrationBuilder.RenameColumn(
                name: "ReorderQuantity",
                table: "inventory_items",
                newName: "LowStockThreshold");

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "inventory_items",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }
    }
}
