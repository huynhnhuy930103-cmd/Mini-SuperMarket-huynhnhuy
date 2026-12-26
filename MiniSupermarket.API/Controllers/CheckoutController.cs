/*
 * Ho ten sinh vien: Huynh Nhu Y
 * Ma sinh vien: 2124110207
 * Ngay tao: 26/12/2026
 * Mo ta: API Thanh toan POS da bang duoc bao ve boi SqlTransaction (ACID - Tiet 5)
 */
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CheckoutController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // POST: api/checkout
        // Chuc nang: Thanh toan hoa don, tru ton kho va tich diem trong 1 Transaction
        // =========================================================================
        [HttpPost]
        public IActionResult ProcessCheckout([FromBody] PosCheckoutRequestDto request)
        {
            // 1. Kiem tra tinh hop le cua gio hang
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });
            }

            if (string.IsNullOrWhiteSpace(request.CashierUsername))
            {
                return BadRequest(new { message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });
            }

            if (request.Items.Any(i => i.Quantity <= 0 || i.UnitPrice < 0))
            {
                return BadRequest(new { message = "Số lượng phải > 0 và đơn giá không được âm!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // 2. KHOI TAO TRANSACTION (Bat dau phien giao dich khep kin bao ve ACID)
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 2.1. Tra cuu UserId tu CashierUsername trong bang Users
                    int userId = 0;
                    const string findUserSql = "SELECT UserId FROM Users WHERE Username = @Username";
                    using (SqlCommand cmdUser = new SqlCommand(findUserSql, connection, transaction))
                    {
                        cmdUser.Parameters.AddWithValue("@Username", request.CashierUsername.Trim());
                        object? userResult = cmdUser.ExecuteScalar();
                        if (userResult == null || userResult == DBNull.Value)
                        {
                            throw new InvalidOperationException(
                                $"Không tìm thấy tài khoản thu ngân '{request.CashierUsername}' trong hệ thống!");
                        }
                        userId = Convert.ToInt32(userResult);
                    }

                    // Tinh toan tong tien, tong so luong va diem thuong tich luy
                    decimal totalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);
                    decimal discountAmount = Math.Max(0m, request.DiscountAmount);
                    decimal finalAmount = Math.Max(0m, totalAmount - discountAmount);
                    int totalItems = request.Items.Sum(i => i.Quantity);

                    // Quy tac tich diem sieu thi: Cu moi 10.000d mua hang duoc tang 1 diem thuong
                    int rewardPoints = (int)(finalAmount / 10000);

                    // Sinh ma hoa don theo cau truc: HD-YYYYMMDD-XXXX
                    string orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";
                    string paymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod)
                        ? "Tiền mặt"
                        : request.PaymentMethod.Trim();

                    // =====================================================================
                    // BƯỚC 1: TAO HOA DON TONG THE TRONG BANG Orders
                    // =====================================================================
                    string insertOrderSql = @"
                        INSERT INTO Orders (OrderCode, CustomerId, UserId, OrderDate, TotalItems, TotalAmount, DiscountAmount, FinalAmount, PaymentMethod, Status)
                        OUTPUT INSERTED.OrderId
                        VALUES (@OrderCode, @CustomerId, @UserId, GETDATE(), @TotalItems, @TotalAmount, @DiscountAmount, @FinalAmount, @PaymentMethod, @Status)";

                    int orderId = 0;
                    using (SqlCommand cmdOrder = new SqlCommand(insertOrderSql, connection, transaction))
                    {
                        cmdOrder.Parameters.AddWithValue("@OrderCode", orderCode);
                        cmdOrder.Parameters.AddWithValue("@CustomerId", request.CustomerId > 0 ? request.CustomerId : DBNull.Value);
                        cmdOrder.Parameters.AddWithValue("@UserId", userId);
                        cmdOrder.Parameters.AddWithValue("@TotalItems", totalItems);
                        cmdOrder.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        cmdOrder.Parameters.AddWithValue("@DiscountAmount", discountAmount);
                        cmdOrder.Parameters.AddWithValue("@FinalAmount", finalAmount);
                        cmdOrder.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                        cmdOrder.Parameters.AddWithValue("@Status", "Completed");

                        // ExecuteScalar() tra ve gia tri OrderId vua duoc he thong sinh ra
                        orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                    }

                    // =====================================================================
                    // BƯỚC 2 & 3: XU LY TUNG MON HANG (KIEM TRA, LUU CHI TIET VA TRU TON KHO)
                    // =====================================================================
                    foreach (var item in request.Items)
                    {
                        // 3.1. Kiem tra so luong ton kho thuc te truoc khi tru
                        string checkStockSql = "SELECT StockQuantity, ProductName FROM Products WHERE ProductId = @ProductId";
                        int currentStock = 0;
                        string productName = string.Empty;

                        using (SqlCommand cmdCheck = new SqlCommand(checkStockSql, connection, transaction))
                        {
                            cmdCheck.Parameters.AddWithValue("@ProductId", item.ProductId);

                            using (SqlDataReader reader = cmdCheck.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {item.ProductId}");
                                }
                                currentStock = Convert.ToInt32(reader["StockQuantity"]);
                                productName = reader["ProductName"].ToString() ?? string.Empty;
                            }
                        }

                        // 3.2. DIEM KIEM SOAT LOGIC: Neu so luong mua vuot qua ton kho -> Kich hoat Exception
                        if (currentStock < item.Quantity)
                        {
                            throw new InvalidOperationException(
                                $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                                $"(Tồn kho thực tế: {currentStock}, Số lượng yêu cầu mua: {item.Quantity})");
                        }

                        // 3.3. Them dong chi tiet vao bang OrderDetails (cot SubTotal theo schema CSDL)
                        string insertDetailSql = @"
                            INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, SubTotal)
                            VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @SubTotal)";

                        using (SqlCommand cmdDetail = new SqlCommand(insertDetailSql, connection, transaction))
                        {
                            cmdDetail.Parameters.AddWithValue("@OrderId", orderId);
                            cmdDetail.Parameters.AddWithValue("@ProductId", item.ProductId);
                            cmdDetail.Parameters.AddWithValue("@Quantity", item.Quantity);
                            cmdDetail.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                            cmdDetail.Parameters.AddWithValue("@SubTotal", item.Quantity * item.UnitPrice);
                            cmdDetail.ExecuteNonQuery();
                        }

                        // 3.4. Khau tru so luong ton kho trong bang Products
                        string updateStockSql = @"
                            UPDATE Products
                            SET StockQuantity = StockQuantity - @Qty
                            WHERE ProductId = @ProductId";

                        using (SqlCommand cmdStock = new SqlCommand(updateStockSql, connection, transaction))
                        {
                            cmdStock.Parameters.AddWithValue("@Qty", item.Quantity);
                            cmdStock.Parameters.AddWithValue("@ProductId", item.ProductId);
                            cmdStock.ExecuteNonQuery();
                        }
                    }

                    // =====================================================================
                    // BƯỚC 4: CONG DIEM TICH LUY CHO KHACH HANG TRONG BANG Customers
                    // =====================================================================
                    if (rewardPoints > 0 && request.CustomerId > 0)
                    {
                        string updatePointsSql = @"
                            UPDATE Customers
                            SET RewardPoints = RewardPoints + @Points
                            WHERE CustomerId = @CustomerId";

                        using (SqlCommand cmdCustomer = new SqlCommand(updatePointsSql, connection, transaction))
                        {
                            cmdCustomer.Parameters.AddWithValue("@Points", rewardPoints);
                            cmdCustomer.Parameters.AddWithValue("@CustomerId", request.CustomerId);
                            int rows = cmdCustomer.ExecuteNonQuery();
                            if (rows == 0)
                            {
                                throw new InvalidOperationException($"Không tìm thấy khách hàng có ID: {request.CustomerId}");
                            }
                        }
                    }

                    // =====================================================================
                    // BƯỚC 5: XAC NHAN LUU VINH VIEN TOAN BO THAO TAC (COMMIT)
                    // =====================================================================
                    transaction.Commit();

                    return Ok(new
                    {
                        success = true,
                        message = "Thanh toán hóa đơn POS thành công!",
                        orderId = orderId,
                        orderCode = orderCode,
                        totalItems = totalItems,
                        finalAmount = finalAmount,
                        rewardPointsAdded = request.CustomerId > 0 ? rewardPoints : 0
                    });
                }
                catch (Exception ex)
                {
                    // =====================================================================
                    // BƯỚC 6: HOAN TAC TOAN BO DU LIEU SACH SE KHI CO BAT KY LOI NAO (ROLLBACK)
                    // =====================================================================
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                        });
                    }

                    return BadRequest(new
                    {
                        success = false,
                        message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                        errorDetail = ex.Message
                    });
                }
            }
        }

        // =========================================================================
        // BÀI TẬP MỞ RỘNG (TIẾT 5): DELETE: api/checkout/cancel/{orderId}
        // Chuc nang: Huy don hang, hoan tra ton kho, tru lai diem thuong trong Transaction
        // =========================================================================
        [HttpDelete("cancel/{orderId:int}")]
        public IActionResult CancelOrder(int orderId)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 1. Kiem tra hoa don va lay CustomerId, FinalAmount de tinh lai diem thuong
                    string getOrderSql = "SELECT CustomerId, FinalAmount FROM Orders WHERE OrderId = @OrderId";
                    int? customerId = null;
                    decimal finalAmount = 0m;

                    using (SqlCommand cmdGet = new SqlCommand(getOrderSql, connection, transaction))
                    {
                        cmdGet.Parameters.AddWithValue("@OrderId", orderId);
                        using (SqlDataReader reader = cmdGet.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new InvalidOperationException($"Không tìm thấy hóa đơn ID = {orderId} để hủy!");
                            }

                            customerId = reader["CustomerId"] == DBNull.Value
                                ? null
                                : Convert.ToInt32(reader["CustomerId"]);
                            finalAmount = reader["FinalAmount"] == DBNull.Value
                                ? 0m
                                : Convert.ToDecimal(reader["FinalAmount"]);
                        }
                    }

                    int pointsToDeduct = (int)(finalAmount / 10000);

                    // 2. Lay danh sach san pham da mua de hoan tra kho
                    var itemsToRestore = new List<(int ProductId, int Quantity)>();
                    string getDetailsSql = "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";

                    using (SqlCommand cmdDetails = new SqlCommand(getDetailsSql, connection, transaction))
                    {
                        cmdDetails.Parameters.AddWithValue("@OrderId", orderId);
                        using (SqlDataReader reader = cmdDetails.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                itemsToRestore.Add((
                                    Convert.ToInt32(reader["ProductId"]),
                                    Convert.ToInt32(reader["Quantity"])
                                ));
                            }
                        }
                    }

                    // 3. Hoan tra ton kho trong bang Products
                    foreach (var item in itemsToRestore)
                    {
                        string restoreStockSql = @"
                            UPDATE Products
                            SET StockQuantity = StockQuantity + @Qty
                            WHERE ProductId = @ProductId";

                        using (SqlCommand cmdRestore = new SqlCommand(restoreStockSql, connection, transaction))
                        {
                            cmdRestore.Parameters.AddWithValue("@Qty", item.Quantity);
                            cmdRestore.Parameters.AddWithValue("@ProductId", item.ProductId);
                            cmdRestore.ExecuteNonQuery();
                        }
                    }

                    // 4. Khau tru diem thuong da tich cua khach hang
                    if (customerId.HasValue && pointsToDeduct > 0)
                    {
                        string deductPointsSql = @"
                            UPDATE Customers
                            SET RewardPoints = CASE
                                WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                                ELSE 0
                            END
                            WHERE CustomerId = @CustomerId";

                        using (SqlCommand cmdDeduct = new SqlCommand(deductPointsSql, connection, transaction))
                        {
                            cmdDeduct.Parameters.AddWithValue("@Pts", pointsToDeduct);
                            cmdDeduct.Parameters.AddWithValue("@CustomerId", customerId.Value);
                            cmdDeduct.ExecuteNonQuery();
                        }
                    }

                    // 5. Xoa chi tiet hoa don truoc (tranh vi pham rang buoc khoa ngoai)
                    string deleteDetailsSql = "DELETE FROM OrderDetails WHERE OrderId = @OrderId";
                    using (SqlCommand cmdDelDetails = new SqlCommand(deleteDetailsSql, connection, transaction))
                    {
                        cmdDelDetails.Parameters.AddWithValue("@OrderId", orderId);
                        cmdDelDetails.ExecuteNonQuery();
                    }

                    // 6. Xoa hoa don tong trong bang Orders
                    string deleteOrderSql = "DELETE FROM Orders WHERE OrderId = @OrderId";
                    using (SqlCommand cmdDelOrder = new SqlCommand(deleteOrderSql, connection, transaction))
                    {
                        cmdDelOrder.Parameters.AddWithValue("@OrderId", orderId);
                        cmdDelOrder.ExecuteNonQuery();
                    }

                    // 7. Xac nhan luu vinh vien (Commit)
                    transaction.Commit();

                    return Ok(new
                    {
                        success = true,
                        message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả toàn bộ tồn kho vào CSDL!"
                    });
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                        });
                    }

                    return BadRequest(new
                    {
                        success = false,
                        message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                        errorDetail = ex.Message
                    });
                }
            }
        }
    }
}
