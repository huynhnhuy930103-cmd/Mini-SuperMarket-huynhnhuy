/*
 * Ho ten sinh vien: Huynh Nhu Y
 * Ma sinh vien: 2124110207
 * Mo ta: Tiet 4 - Chuong trinh kiem chung co che Rollback cua SqlTransaction (ACID)
 */
using System;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai4_GiaoDich_Transaction
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== TIẾT 4: THỬ NGHIỆM ĐIỀU KHIỂN SQLTRANSACTION ===");

            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();

                // Đọc tồn kho ban đầu của SP 1 để đối chiếu trước/sau khi Rollback
                int initialStock = GetStockByProductId(connection, 1);
                Console.WriteLine($"-> Tồn kho ban đầu của SP ID=1: {initialStock}");

                // 1. Khởi tạo Transaction
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    Console.WriteLine("-> Bắt đầu phiên giao dịch...");

                    // 2. Thao tác 1: Trừ 5 đơn vị tồn kho của Sản phẩm ID = 1 (Hợp lệ)
                    string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
                    using (SqlCommand cmd1 = new SqlCommand(sqlStep1, connection, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@Qty", 5);
                        cmd1.Parameters.AddWithValue("@Id", 1);
                        int r1 = cmd1.ExecuteNonQuery();
                        Console.WriteLine($"-> Bước 1: Đã trừ tồn kho SP 1 (Số dòng tác động: {r1}).");
                    }

                    // 3. Thao tác 2: Giả lập mặt hàng thứ 2 bị hết tồn kho -> Ném ngoại lệ
                    Console.WriteLine("-> Bước 2: Chuẩn bị thực thi thao tác lỗi giả lập...");
                    bool isInventoryShortage = true;
                    if (isInventoryShortage)
                    {
                        throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
                    }

                    // 4. Nếu không có lỗi thì mới Commit
                    transaction.Commit();
                    Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
                }
                catch (Exception ex)
                {
                    // 5. Khi bắt được lỗi -> Lập tức Rollback
                    Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
                    try
                    {
                        transaction.Rollback();
                        Console.WriteLine("-> [HỆ THỐNG]: Đã kích hoạt transaction.Rollback()!");
                        Console.WriteLine("-> Toàn bộ thay đổi của Bước 1 đã được hoàn trả, tồn kho SP 1 không bị trừ!");
                    }
                    catch (Exception rollbackEx)
                    {
                        Console.WriteLine($"-> [LỖI NGHIÊM TRỌNG KHI ROLLBACK]: {rollbackEx.Message}");
                    }
                }

                // Kiểm tra lại tồn kho sau khi Rollback
                int finalStock = GetStockByProductId(connection, 1);
                Console.WriteLine($"-> Tồn kho sau giao dịch của SP ID=1: {finalStock}");
            }
        }

        private static int GetStockByProductId(SqlConnection connection, int productId)
        {
            const string sql = "SELECT StockQuantity FROM Products WHERE ProductId = @Id";
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Id", productId);
                object? result = cmd.ExecuteScalar();
                return (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
            }
        }
    }
}
