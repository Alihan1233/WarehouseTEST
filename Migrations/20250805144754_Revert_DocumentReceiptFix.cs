using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarehouseApp.Migrations
{
    /// <inheritdoc />
    public partial class Revert_DocumentReceiptFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptResources_Receipts_ReceiptId",
                table: "ReceiptResources");

            migrationBuilder.DropTable(
                name: "Receipts");

            migrationBuilder.RenameColumn(
                name: "ReceiptId",
                table: "ReceiptResources",
                newName: "DocumentReceiptId");

            migrationBuilder.RenameIndex(
                name: "IX_ReceiptResources_ReceiptId",
                table: "ReceiptResources",
                newName: "IX_ReceiptResources_DocumentReceiptId");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "ReceiptResources",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.CreateTable(
                name: "DocumentReceipts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Number = table.Column<string>(type: "TEXT", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentReceipts", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentReceipts_Number",
                table: "DocumentReceipts",
                column: "Number",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptResources_DocumentReceipts_DocumentReceiptId",
                table: "ReceiptResources",
                column: "DocumentReceiptId",
                principalTable: "DocumentReceipts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptResources_DocumentReceipts_DocumentReceiptId",
                table: "ReceiptResources");

            migrationBuilder.DropTable(
                name: "DocumentReceipts");

            migrationBuilder.RenameColumn(
                name: "DocumentReceiptId",
                table: "ReceiptResources",
                newName: "ReceiptId");

            migrationBuilder.RenameIndex(
                name: "IX_ReceiptResources_DocumentReceiptId",
                table: "ReceiptResources",
                newName: "IX_ReceiptResources_ReceiptId");

            migrationBuilder.AlterColumn<double>(
                name: "Quantity",
                table: "ReceiptResources",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.CreateTable(
                name: "Receipts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Number = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Receipts", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_Number",
                table: "Receipts",
                column: "Number",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptResources_Receipts_ReceiptId",
                table: "ReceiptResources",
                column: "ReceiptId",
                principalTable: "Receipts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
