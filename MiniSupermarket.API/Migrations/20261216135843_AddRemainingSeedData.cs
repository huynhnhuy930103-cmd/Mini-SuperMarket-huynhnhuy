using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddRemainingSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP.HCM", "Nguyễn Văn An", "Bạc", "0900000001", 120 },
                    { 2, "Quận 3, TP.HCM", "Trần Thị Bình", "Vàng", "0900000002", 250 },
                    { 3, "Thủ Đức, TP.HCM", "Lê Minh Cường", "Chuẩn", "0900000003", 80 },
                    { 4, "Quận 7, TP.HCM", "Phạm Thị Dung", "Kim cương", "0900000004", 500 },
                    { 5, "Bình Thạnh, TP.HCM", "Hoàng Văn Em", "Bạc", "0900000005", 160 },
                    { 6, "Gò Vấp, TP.HCM", "Vũ Thị Giang", "Vàng", "0900000006", 320 },
                    { 7, "Tân Bình, TP.HCM", "Đặng Quốc Huy", "Chuẩn", "0900000007", 40 },
                    { 8, "Phú Nhuận, TP.HCM", "Bùi Ngọc Lan", "Kim cương", "0900000008", 600 },
                    { 9, "Quận 5, TP.HCM", "Đỗ Thành Nam", "Vàng", "0900000009", 210 },
                    { 10, "Quận 10, TP.HCM", "Ngô Thị Oanh", "Chuẩn", "0900000010", 90 },
                    { 11, "Quận 12, TP.HCM", "Dương Minh Phúc", "Bạc", "0900000011", 180 },
                    { 12, "Nhà Bè, TP.HCM", "Hồ Thị Quỳnh", "Vàng", "0900000012", 450 },
                    { 13, "Bình Chánh, TP.HCM", "Mai Quốc Thắng", "Chuẩn", "0900000013", 30 },
                    { 14, "Hóc Môn, TP.HCM", "Phan Thị Uyên", "Kim cương", "0900000014", 700 },
                    { 15, "Củ Chi, TP.HCM", "Cao Văn Việt", "Vàng", "0900000015", 275 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Description", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "SF0001", 1, null, 185000m, "Thịt ba rọi heo VietGAP", 50 },
                    { 2, "SF0002", 1, null, 160000m, "Thịt nạc vai heo VietGAP", 40 },
                    { 3, "SF0003", 2, null, 220000m, "Thịt heo hữu cơ thảo mộc", 30 },
                    { 4, "SF0004", 3, null, 145000m, "Thịt heo xay nguyên chất", 35 },
                    { 5, "SF0005", 1, null, 195000m, "Sườn non heo sạch", 25 },
                    { 6, "SF0006", 4, null, 280000m, "Thăn bò tươi nội địa", 20 },
                    { 7, "SF0007", 5, null, 320000m, "Ba chỉ bò Mỹ nhập khẩu", 18 },
                    { 8, "SF0008", 6, null, 145000m, "Gà ta làm sạch", 22 },
                    { 9, "SF0009", 7, null, 110000m, "Ức gà phi lê", 40 },
                    { 10, "SF0010", 8, null, 175000m, "Vịt cỏ làm sạch", 15 },
                    { 11, "SF0011", 9, null, 205000m, "Sườn heo ướp mật ong", 20 },
                    { 12, "SF0012", 10, null, 250000m, "Thịt bò cấp đông", 25 },
                    { 13, "SF0013", 11, null, 38000m, "Trứng gà ta (vỉ 10 quả)", 60 },
                    { 14, "SF0014", 12, null, 42000m, "Trứng vịt tươi (vỉ 10 quả)", 45 },
                    { 15, "SF0015", 12, null, 30000m, "Trứng cút tươi (vỉ 30 quả)", 50 },
                    { 16, "SF0016", 13, null, 55000m, "Trứng gà Omega-3", 35 },
                    { 17, "SF0017", 14, null, 48000m, "Trứng muối (hộp 6 quả)", 25 },
                    { 18, "SF0018", 15, null, 220000m, "Combo thịt heo và trứng gà", 12 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quản trị viên", true, "123456", "Admin", "admin" },
                    { 2, new DateTime(2026, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhân viên thu ngân", true, "123456", "Cashier", "cashier" },
                    { 3, new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nguyễn Văn An", true, "123456", "Cashier", "cashier01" },
                    { 4, new DateTime(2026, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Trần Thị Bình", true, "123456", "Cashier", "cashier02" },
                    { 5, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lê Minh Cường", true, "123456", "Cashier", "cashier03" },
                    { 6, new DateTime(2026, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phạm Thị Dung", true, "123456", "Cashier", "cashier04" },
                    { 7, new DateTime(2026, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hoàng Văn Em", true, "123456", "Cashier", "cashier05" },
                    { 8, new DateTime(2026, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vũ Thị Giang", true, "123456", "Cashier", "cashier06" },
                    { 9, new DateTime(2026, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đặng Quốc Huy", true, "123456", "Cashier", "cashier07" },
                    { 10, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bùi Ngọc Lan", true, "123456", "Cashier", "cashier08" },
                    { 11, new DateTime(2026, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đỗ Thành Nam", true, "123456", "Cashier", "cashier09" },
                    { 12, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ngô Thị Oanh", true, "123456", "Cashier", "cashier10" },
                    { 13, new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dương Minh Phúc", true, "123456", "Cashier", "cashier11" },
                    { 14, new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hồ Thị Quỳnh", true, "123456", "Cashier", "cashier12" },
                    { 15, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mai Quốc Thắng", true, "123456", "Cashier", "cashier13" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "DiscountAmount", "FinalAmount", "OrderCode", "OrderDate", "PaymentMethod", "Status", "TotalAmount", "TotalItems", "UserId" },
                values: new object[,]
                {
                    { 1, 1, 0m, 370000m, "SFORD001", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 370000m, 2, 1 },
                    { 2, 2, 10000m, 150000m, "SFORD002", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Completed", 160000m, 1, 2 },
                    { 3, 3, 0m, 114000m, "SFORD003", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 114000m, 3, 3 },
                    { 4, 4, 40000m, 600000m, "SFORD004", new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Completed", 640000m, 2, 4 },
                    { 5, 5, 0m, 145000m, "SFORD005", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 145000m, 1, 5 },
                    { 6, 6, 20000m, 270000m, "SFORD006", new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Completed", 290000m, 2, 6 },
                    { 7, 7, 0m, 320000m, "SFORD007", new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 320000m, 1, 7 },
                    { 8, 8, 6000m, 70000m, "SFORD008", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Completed", 76000m, 2, 8 },
                    { 9, 9, 0m, 126000m, "SFORD009", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 126000m, 3, 9 },
                    { 10, 10, 5000m, 50000m, "SFORD010", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Completed", 55000m, 1, 10 },
                    { 11, 11, 0m, 96000m, "SFORD011", new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 96000m, 2, 11 },
                    { 12, 12, 20000m, 260000m, "SFORD012", new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Completed", 280000m, 1, 12 },
                    { 13, 13, 0m, 60000m, "SFORD013", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 60000m, 2, 13 },
                    { 14, 14, 5000m, 170000m, "SFORD014", new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Completed", 175000m, 1, 14 },
                    { 15, 15, 30000m, 350000m, "SFORD015", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Completed", 380000m, 2, 15 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "SubTotal", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 2, 370000m, 185000m },
                    { 2, 2, 2, 1, 160000m, 160000m },
                    { 3, 3, 13, 3, 114000m, 38000m },
                    { 4, 4, 7, 2, 640000m, 320000m },
                    { 5, 5, 4, 1, 145000m, 145000m },
                    { 6, 6, 8, 2, 290000m, 145000m },
                    { 7, 7, 7, 1, 320000m, 320000m },
                    { 8, 8, 13, 2, 76000m, 38000m },
                    { 9, 9, 14, 3, 126000m, 42000m },
                    { 10, 10, 16, 1, 55000m, 55000m },
                    { 11, 11, 17, 2, 96000m, 48000m },
                    { 12, 12, 6, 1, 280000m, 280000m },
                    { 13, 13, 15, 2, 60000m, 30000m },
                    { 14, 14, 10, 1, 175000m, 175000m },
                    { 15, 15, 3, 1, 220000m, 220000m },
                    { 16, 15, 2, 1, 160000m, 160000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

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
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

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
                keyValue: 10);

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
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);
        }
    }
}
