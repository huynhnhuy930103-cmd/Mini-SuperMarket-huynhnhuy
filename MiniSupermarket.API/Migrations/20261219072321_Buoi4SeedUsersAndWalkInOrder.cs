using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class Buoi4SeedUsersAndWalkInOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Customers_CustomerId",
                table: "Orders");

            migrationBuilder.AlterColumn<int>(
                name: "CustomerId",
                table: "Orders",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 16, new DateTime(2026, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nguyễn Quản Trị", true, "123456", "Admin", "admin01" },
                    { 17, new DateTime(2026, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Trần Giám Đốc", true, "123456", "Admin", "admin02" },
                    { 18, new DateTime(2026, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ngô Quản Kho", true, "123456", "Warehouse", "ware01" },
                    { 19, new DateTime(2026, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bùi Kiểm Kê", true, "123456", "Warehouse", "ware02" },
                    { 20, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dương Thủ Kho", true, "123456", "Warehouse", "ware03" },
                    { 21, new DateTime(2026, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lý Nhập Hàng", true, "123456", "Warehouse", "ware04" },
                    { 22, new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đặng Hỗ Trợ", true, "123456", "Admin", "admin_backup" },
                    { 23, new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Trương Vận Chuyển", true, "123456", "Warehouse", "ware05" },
                    { 24, new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mai Giám Sát", true, "123456", "Admin", "supervisor" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Customers_CustomerId",
                table: "Orders",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Customers_CustomerId",
                table: "Orders");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 24);

            migrationBuilder.AlterColumn<int>(
                name: "CustomerId",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Customers_CustomerId",
                table: "Orders",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
