using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mini_SuperMarket_vohoaian.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFamilyFreshProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                column: "ProductName",
                value: "Táo Envy New Zealand Family Fresh hộp 1kg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                column: "ProductName",
                value: "Ức gà phi lê Family Fresh khay 500g");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                column: "ProductName",
                value: "Bánh mì sandwich Family Fresh gói 300g");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                column: "ProductName",
                value: "Táo Envy New Zealand hộp 1kg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                column: "ProductName",
                value: "Ức gà phi lê CP khay 500g");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                column: "ProductName",
                value: "Bánh mì sandwich Kinh Đô gói 300g");
        }
    }
}
