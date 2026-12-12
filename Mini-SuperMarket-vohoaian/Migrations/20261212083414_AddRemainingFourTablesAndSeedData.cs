using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mini_SuperMarket_vohoaian.Migrations
{
    /// <inheritdoc />
    public partial class AddRemainingFourTablesAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products");

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CustomerName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MembershipRank = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FullName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Role = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderCode = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 6, "Gạo & Ngũ cốc", "Gạo thơm ST25, yến mạch, đậu các loại." },
                    { 7, "Thực phẩm đông lạnh", "Cá viên, xúc xích, há cảo cấp đông." },
                    { 8, "Rau củ & Trái cây tươi", "Rau xanh Đà Lạt, trái cây theo mùa." },
                    { 9, "Thịt, Cá & Hải sản", "Thịt heo sạch, ức gà, cá hồi phi lê." },
                    { 10, "Chăm sóc cá nhân", "Dầu gội, sữa tắm, kem đánh răng." },
                    { 11, "Hóa mỹ phẩm & Giặt tẩy", "Nước giặt, nước rửa chén, lau sàn." },
                    { 12, "Đồ dùng gia đình", "Khăn giấy, màng bọc thực phẩm, hộp nhựa." },
                    { 13, "Cà phê & Ngũ cốc pha uống", "Cà phê hòa tan, ca cao, trà túi lọc." },
                    { 14, "Bánh mì & Bánh tươi", "Bánh mì sandwich, bánh bông lan tươi." },
                    { 15, "Đồ dùng cho Mẹ & Bé", "Tã giấy, khăn ướt, sữa bột trẻ em." }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP. HCM", "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, "Quận 3, TP. HCM", "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, "Quận Gò Vấp, TP. HCM", "Lê Văn C", "Chuẩn", "0983344556", 10 },
                    { 4, "Quận Bình Thạnh, TP. HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "Quận Phú Nhuận, TP. HCM", "Võ Thành Nam", "Bạc", "0909567890", 80 },
                    { 6, "TP. Thủ Đức, TP. HCM", "Hoàng Minh Tuấn", "Vàng", "0912345606", 210 },
                    { 7, "Quận 7, TP. HCM", "Đặng Thu Hà", "Chuẩn", "0912345607", 25 },
                    { 8, "Quận Tân Bình, TP. HCM", "Bùi Quang Hải", "Bạch Kim", "0912345608", 640 },
                    { 9, "Quận 10, TP. HCM", "Ngô Thanh Vân", "Bạc", "0912345609", 95 },
                    { 10, "Quận 5, TP. HCM", "Lý Quốc Khánh", "Chuẩn", "0912345610", 15 },
                    { 11, "Quận Tân Phú, TP. HCM", "Trương Mỹ Linh", "Vàng", "0912345611", 180 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber" },
                values: new object[] { 12, "Quận 12, TP. HCM", "Đỗ Văn Hùng", "Chuẩn", "0912345612" });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 13, "Quận Bình Tân, TP. HCM", "Phan Thanh Tâm", "Bạc", "0912345613", 75 },
                    { 14, "Quận 4, TP. HCM", "Vũ Ngọc Diệp", "Bạch Kim", "0912345614", 550 },
                    { 15, "Quận 9, TP. Thủ Đức", "Mai Xuân Trường", "Vàng", "0912345615", 160 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8935001000001", 1, 42000m, "Bánh quy bơ Cosy Marie 288g", 120 },
                    { 2, "8935001000002", 2, 10000m, "Trà Ô Long Tea+ Plus chai 450ml", 240 },
                    { 3, "8935001000003", 3, 32000m, "Sữa tươi tiệt trùng Vinamilk ít đường lốc 4x180ml", 150 },
                    { 4, "8935001000004", 4, 118000m, "Mì Hảo Hảo tôm chua cay thùng 30 gói", 85 },
                    { 5, "8935001000005", 5, 45000m, "Nước mắm Nam Ngư Đệ Nhị chai 900ml", 110 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "FullName", "IsActive", "PasswordHash", "PhoneNumber", "Role", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 10, 8, 0, 0, 0, DateTimeKind.Unspecified), "Võ Hoài An", true, "AQAAAAIAAYagAAAAENzHELQJgBDjaF1rMyQA92F+eLU4nDvY6/XYT4uFE3/7mwn+PhJIO6JaJklt5y8eGw==", "0901000001", "Admin", "admin" },
                    { 2, new DateTime(2026, 1, 10, 8, 15, 0, 0, DateTimeKind.Unspecified), "Nguyễn Minh Quân", true, "AQAAAAIAAYagAAAAEHITQl9JrNSPDB7PI+0cWvq3ge9lep9syeS9ViWAN/a12M8ouHmPcuQidaHnuGP+sQ==", "0901000002", "Admin", "admin_quanly" },
                    { 3, new DateTime(2026, 1, 10, 8, 30, 0, 0, DateTimeKind.Unspecified), "Trần Hoàng Phúc", true, "AQAAAAIAAYagAAAAEHtTrKr/LVOUNRYUiJCisxUhkrmTzsNtfBOg91cwS5SqCwJYHPsp7w3oULN/qglygQ==", "0901000003", "Admin", "admin_kho" },
                    { 4, new DateTime(2026, 1, 12, 8, 0, 0, 0, DateTimeKind.Unspecified), "Lê Thị Thu Ngân", true, "AQAAAAIAAYagAAAAEIEb3AzANPJ6pSdiJlOXsma+kocooNoKgHZkYAkY6bKVL+gkAcz02cM9B5wmVLXuNg==", "0901000004", "Cashier", "cashier" },
                    { 5, new DateTime(2026, 1, 12, 8, 30, 0, 0, DateTimeKind.Unspecified), "Phạm Gia Huy", true, "AQAAAAIAAYagAAAAEHwMOkG6OdlTzXfG/2nAXOxapjtk7FD1lDhXqFlKaX2eetdjiu5n0/v013i8jWfm5g==", "0901000005", "Cashier", "cashier02" },
                    { 6, new DateTime(2026, 1, 13, 8, 0, 0, 0, DateTimeKind.Unspecified), "Đặng Ngọc Mai", true, "AQAAAAIAAYagAAAAEDnfo+/V3i1pxIFJbL0NZlHdA3UjKDT9fnUhFElX25wfGXLe6PczcT4ZBKgC9C/N1Q==", "0901000006", "Cashier", "cashier03" },
                    { 7, new DateTime(2026, 1, 13, 8, 30, 0, 0, DateTimeKind.Unspecified), "Hoàng Quốc Bảo", true, "AQAAAAIAAYagAAAAEBNWHbfd95yfoMzxbB8DRKtfhW+ce7Ddmf7/H8cduKvXHu3m0tvpLQa70X/rnOeFEA==", "0901000007", "Cashier", "cashier04" },
                    { 8, new DateTime(2026, 1, 14, 8, 0, 0, 0, DateTimeKind.Unspecified), "Vũ Thanh Thảo", true, "AQAAAAIAAYagAAAAEIG7BTVAoCb8g0lwKuyxwF6izK1MzP1thNfYfW3yRn74//uD4ds/3sYSRDypxCsNjA==", "0901000008", "Cashier", "cashier05" },
                    { 9, new DateTime(2026, 1, 14, 8, 30, 0, 0, DateTimeKind.Unspecified), "Bùi Tuấn Kiệt", true, "AQAAAAIAAYagAAAAEP0AJFfZHMDusPgah7UpRkC7TvCwfsj+Pmd/h1ncne79pTjOxfX239clmufXp/o81A==", "0901000009", "Cashier", "cashier06" },
                    { 10, new DateTime(2026, 1, 15, 8, 0, 0, 0, DateTimeKind.Unspecified), "Đỗ Khánh Linh", true, "AQAAAAIAAYagAAAAEIsNr/06Q8oJ19AvKIVdM04k7g/d+fkKTFaxNeUMe19vgR6AYZZbRfzpoJm1xOfdQw==", "0901000010", "Cashier", "cashier07" },
                    { 11, new DateTime(2026, 1, 15, 8, 30, 0, 0, DateTimeKind.Unspecified), "Ngô Đức Trọng", true, "AQAAAAIAAYagAAAAEIHT1kRsU1MGpPc89Y2mpKxNwFK0oa5wpXdzbo7mgyYUSHoSzoHdB2ttrns+N56MRg==", "0901000011", "Cashier", "cashier08" },
                    { 12, new DateTime(2026, 1, 16, 8, 0, 0, 0, DateTimeKind.Unspecified), "Lý Bảo Châu", true, "AQAAAAIAAYagAAAAEJL56mDMOTkO/Dg6dYMuPP7vOXhVsRldKw49k2IeShQdJPzAIC+UbVlbTHXGJlEs1g==", "0901000012", "Cashier", "cashier09" },
                    { 13, new DateTime(2026, 1, 16, 8, 30, 0, 0, DateTimeKind.Unspecified), "Dương Minh Khôi", true, "AQAAAAIAAYagAAAAEJ/jfVX0Ae2olYb9mVso3RyrV7iW1FS/nJNtQbPP1bu/12PzXjy3z4QAMVN7icg4sw==", "0901000013", "Cashier", "cashier10" },
                    { 14, new DateTime(2026, 1, 17, 8, 0, 0, 0, DateTimeKind.Unspecified), "Trịnh Phương Anh", true, "AQAAAAIAAYagAAAAEJHBSLjeIJ94IyX0K0NDGcL7Ze7p9XgYePUBPwCP+B6VlUPbTew5Z6LET5yeZB/ILA==", "0901000014", "Cashier", "cashier11" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "FullName", "PasswordHash", "PhoneNumber", "Role", "Username" },
                values: new object[] { 15, new DateTime(2026, 1, 17, 8, 30, 0, 0, DateTimeKind.Unspecified), "Phan Nhật Nam", "AQAAAAIAAYagAAAAEPvVVyJsLftU1laW4pCCPFit8lukHRoGMhjbdLJsm1+AHdFG/zXFtY1R2V/IrefaaQ==", "0901000015", "Cashier", "cashier12" });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "DiscountAmount", "OrderCode", "OrderDate", "PaymentMethod", "Status", "SubTotal", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, 1, 4000m, "HD0001", new DateTime(2026, 3, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 84000m, 80000m, 4 },
                    { 2, 2, 0m, "HD0002", new DateTime(2026, 3, 1, 10, 30, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Completed", 60000m, 60000m, 4 },
                    { 3, null, 0m, "HD0003", new DateTime(2026, 3, 2, 11, 5, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 96000m, 96000m, 5 },
                    { 4, 4, 8000m, "HD0004", new DateTime(2026, 3, 2, 14, 20, 0, 0, DateTimeKind.Unspecified), "Thẻ", "Completed", 118000m, 110000m, 5 },
                    { 5, 5, 5000m, "HD0005", new DateTime(2026, 3, 3, 16, 45, 0, 0, DateTimeKind.Unspecified), "Ví MoMo", "Completed", 90000m, 85000m, 6 },
                    { 6, 6, 15000m, "HD0006", new DateTime(2026, 3, 4, 9, 50, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Completed", 350000m, 335000m, 6 },
                    { 7, null, 0m, "HD0007", new DateTime(2026, 3, 4, 15, 10, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 112000m, 112000m, 7 },
                    { 8, 8, 20000m, "HD0008", new DateTime(2026, 3, 5, 17, 30, 0, 0, DateTimeKind.Unspecified), "Thẻ", "Completed", 270000m, 250000m, 8 },
                    { 9, 9, 4000m, "HD0009", new DateTime(2026, 3, 6, 8, 40, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 144000m, 140000m, 9 },
                    { 10, 11, 5000m, "HD0010", new DateTime(2026, 3, 6, 13, 15, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Completed", 165000m, 160000m, 10 },
                    { 11, null, 0m, "HD0011", new DateTime(2026, 3, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 198000m, 198000m, 11 },
                    { 12, 13, 8000m, "HD0012", new DateTime(2026, 3, 7, 18, 25, 0, 0, DateTimeKind.Unspecified), "Ví MoMo", "Completed", 108000m, 100000m, 12 },
                    { 13, 14, 6000m, "HD0013", new DateTime(2026, 3, 8, 9, 35, 0, 0, DateTimeKind.Unspecified), "Thẻ", "Completed", 186000m, 180000m, 13 },
                    { 14, 15, 0m, "HD0014", new DateTime(2026, 3, 8, 15, 50, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 88000m, 88000m, 14 },
                    { 15, null, 0m, "HD0015", new DateTime(2026, 3, 9, 19, 10, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Completed", 70000m, 70000m, 1 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 6, "8935001000006", 6, 175000m, "Gạo thơm ST25 Ông Cua túi 5kg", 60 },
                    { 7, "8935001000007", 7, 56000m, "Xúc xích tiệt trùng Vissan gói 500g", 75 },
                    { 8, "8935001000008", 8, 135000m, "Táo Envy New Zealand hộp 1kg", 40 },
                    { 9, "8935001000009", 9, 48000m, "Ức gà phi lê CP khay 500g", 50 },
                    { 10, "8935001000010", 10, 165000m, "Dầu gội Clear mát lạnh bạc hà 630g", 65 },
                    { 11, "8935001000011", 11, 198000m, "Nước giặt OMO Matic cửa trước túi 3.6kg", 55 },
                    { 12, "8935001000012", 12, 54000m, "Khăn giấy rút Pulppy lốc 3 gói", 130 },
                    { 13, "8935001000013", 13, 62000m, "Cà phê hòa tan G7 3in1 hộp 21 gói", 95 },
                    { 14, "8935001000014", 14, 22000m, "Bánh mì sandwich Kinh Đô gói 300g", 45 },
                    { 15, "8935001000015", 15, 35000m, "Khăn ướt em bé Bobby không mùi gói 100 miếng", 90 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "DiscountAmount", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 4000m, 80000m, 1, 1, 2, 42000m },
                    { 2, 0m, 60000m, 2, 2, 6, 10000m },
                    { 3, 0m, 96000m, 3, 3, 3, 32000m },
                    { 4, 8000m, 110000m, 4, 4, 1, 118000m },
                    { 5, 5000m, 85000m, 5, 5, 2, 45000m },
                    { 6, 15000m, 335000m, 6, 6, 2, 175000m },
                    { 7, 0m, 112000m, 7, 7, 2, 56000m },
                    { 8, 20000m, 250000m, 8, 8, 2, 135000m },
                    { 9, 4000m, 140000m, 9, 9, 3, 48000m },
                    { 10, 5000m, 160000m, 10, 10, 1, 165000m },
                    { 11, 0m, 198000m, 11, 11, 1, 198000m },
                    { 12, 8000m, 100000m, 12, 12, 2, 54000m },
                    { 13, 6000m, 180000m, 13, 13, 3, 62000m },
                    { 14, 0m, 88000m, 14, 14, 4, 22000m },
                    { 15, 0m, 70000m, 15, 15, 2, 35000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Products_Barcode",
                table: "Products");

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
