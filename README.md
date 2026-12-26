# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 5 – ADO.NET Thuần (`Microsoft.Data.SqlClient`), Stored Procedure & Giao dịch Chuẩn ACID (`SqlTransaction`)

---

## 🏗️ 1. Mô hình Kiến trúc & Mục tiêu Buổi 5

Dự án tiếp tục mở rộng từ Solution Buổi 4 (`MiniSupermarket.API` và `MiniSupermarket.WinForms`), đồng thời bổ sung project thực hành Console và các API ADO.NET thuần thao tác trực tiếp với SQL Server (`.\SQLEXPRESS` – Database: `HuynhNhuYMiniSupermarketDb`):

- **`Lab05_Tiet1_AdoNet` (Console App – .NET 9.0):** Thực hành các thành phần cốt lõi của ADO.NET (`SqlConnection`, `SqlCommand`, `SqlParameter`, `ExecuteScalar`, `ExecuteNonQuery`, `SqlDataReader`) và kiểm chứng trực quan cơ chế `Rollback` của `SqlTransaction`.
- **`MiniSupermarket.API` (Backend – .NET 9.0):** Bổ sung các Controller thuần ADO.NET song song với EF Core để tối ưu hiệu năng truy vấn báo cáo bằng **Stored Procedure** và đảm bảo toàn vẹn dữ liệu đa bảng khi thanh toán/hủy đơn POS bằng **`SqlTransaction` (ACID)**.

---

## 📚 2. Nội dung Thực hành theo 5 Tiết

| Tiết | Chủ đề chính | Sản phẩm đạt được |
| :--- | :--- | :--- |
| **Tiết 1** | Làm chủ ADO.NET thuần | Kết nối SQL Server bằng `using`, sử dụng `SqlParameter` chống SQL Injection, phân biệt và vận dụng `ExecuteScalar`, `ExecuteNonQuery`, `SqlDataReader` trên Console App. |
| **Tiết 2** | Tra cứu Barcode tốc độ cao | Xây dựng `AdoProductController` tra cứu mã vạch bằng `SqlDataReader` (forward-only, tối ưu RAM) và caching `DataTable`. |
| **Tiết 3** | Tối ưu báo cáo bằng Stored Procedure | Tạo 3 Stored Procedure trên SQL Server và tích hợp vào `ReportsController` với `CommandType = CommandType.StoredProcedure`, xử lý an toàn `DBNull.Value`. |
| **Tiết 4** | Chuẩn ACID & Vòng đời `SqlTransaction` | Nắm vững 4 đặc tính **ACID** (*Atomicity, Consistency, Isolation, Durability*), viết mẫu `try...catch` với `BeginTransaction()`, `Commit()`, `Rollback()` và mô phỏng trừ kho lỗi giả lập. |
| **Tiết 5** | API Thanh toán POS & Hủy đơn đa bảng | Xây dựng `CheckoutController` thực thi chuỗi nghiệp vụ đa bảng trong 1 `SqlTransaction` duy nhất, sử dụng `OUTPUT INSERTED.OrderId` và kiểm thử thành công 2 kịch bản `Commit` / `Rollback`. |

---

## 🗄️ 3. Danh sách Stored Procedure (SQL Server)

Tất cả thủ tục lưu trữ được tạo trong database **`HuynhNhuYMiniSupermarketDb`** và điều chỉnh tương thích với schema thực tế (`Orders.UserId`, `Orders.OrderDate`, `INNER JOIN Users` để lấy tên thu ngân):

| Tên Stored Procedure | Tham số | Chức năng |
| :--- | :--- | :--- |
| `sp_GetRevenueByCashier` | Không có | Thống kê tổng số hóa đơn, tổng doanh thu (`FinalAmount`) và điểm thưởng quy đổi theo từng thu ngân (`u.Username`). |
| `sp_GetRevenueByDateRange` | `@FromDate DATETIME`, `@ToDate DATETIME` | Báo cáo doanh thu theo từng thu ngân trong khoảng thời gian chỉ định (lọc theo `Orders.OrderDate`). |
| `sp_GetTop5SellingProducts` | Không có | Kết hợp `OrderDetails` và `Products` để thống kê Top 5 mặt hàng có tổng số lượng bán và doanh thu cao nhất. |

---

## 🌐 4. Danh sách API Endpoints Mới (Buổi 5)

Base URL: `https://localhost:7162/api/`

| Nhóm | Method & Route | Công nghệ | Chức năng |
| :--- | :--- | :--- | :--- |
| **Reports** | `GET /api/Reports/revenue-by-cashier` | ADO.NET + SP | Gọi `sp_GetRevenueByCashier`, trả về `CashierRevenueDto`, tổng số thu ngân và tổng doanh thu. |
| **Reports** | `GET /api/Reports/revenue-by-date-range?fromDate=...&toDate=...` | ADO.NET + SP | Gọi `sp_GetRevenueByDateRange` có kiểm tra hợp lệ khoảng ngày (`fromDate <= toDate`). |
| **Reports** | `GET /api/Reports/top5-products` | ADO.NET + SP | Gọi `sp_GetTop5SellingProducts` phục vụ Dashboard Admin. |
| **Checkout** | `POST /api/Checkout` | ADO.NET + `SqlTransaction` | Thanh toán POS đa bảng: tạo `Orders` → kiểm tra tồn kho → lưu `OrderDetails` → trừ tồn kho `Products`. Tự động `Rollback` nếu thiếu hàng. |
| **Checkout** | `DELETE /api/Checkout/cancel/{orderId}` | ADO.NET + `SqlTransaction` | Hủy hóa đơn: kiểm tra tồn tại → cộng trả tồn kho `Products` → xóa `OrderDetails` → xóa `Orders`. Tự động `Rollback` nếu lỗi. |

*(Lưu ý: `ReportsController` kế thừa từ Buổi 4 có gắn `[Authorize(Roles = "Admin")]` nên cần đính kèm JWT Bearer Token khi gọi từ Swagger hoặc Client).*

---

## 🧪 5. Kịch bản Kiểm thử (Test Cases)

### 5.1. Kiểm thử Báo cáo Stored Procedure (Tiết 3)
1. **SSMS:** Chạy `EXEC sp_GetRevenueByCashier;`, `EXEC sp_GetRevenueByDateRange @FromDate='2026-12-01', @ToDate='2026-12-31 23:59:59';`, `EXEC sp_GetTop5SellingProducts;`.
2. **Swagger UI:** Đăng nhập Admin lấy Token → bấm **Authorize** → gọi lần lượt 3 endpoint trong nhóm `Reports` và đối chiếu kết quả `200 OK` khớp 100% với SSMS.

### 5.2. Kiểm thử `SqlTransaction` Rollback trên Console (Tiết 4)
1. Ghi nhớ `StockQuantity` của sản phẩm `ProductId = 1` trên SSMS.
2. Chạy chức năng Tiết 4 trên Console → hệ thống trừ kho SP 1 ở bước 1, gặp lỗi giả lập hết hàng ở bước 2 → kích hoạt `transaction.Rollback()`.
3. Kiểm tra lại trên SSMS: số tồn kho SP 1 **giữ nguyên như ban đầu**.

### 5.3. Kiểm thử API Thanh toán & Hủy đơn POS (Tiết 5)
- **Kịch bản 1 – Thanh toán thành công (`200 OK` / `Commit`):**
  ```json
  {
    "cashierUsername": "cashier01",
    "customerId": 1,
    "items": [
      { "productId": 1, "quantity": 2, "unitPrice": 12500 },
      { "productId": 5, "quantity": 3, "unitPrice": 10000 }
    ]
  }
  ```
  *Đối soát SSMS:* Sinh hóa đơn mới trong `Orders`, 2 dòng trong `OrderDetails`, tồn kho SP 1 giảm 2 và SP 5 giảm 3.

- **Kịch bản 2 – Mua vượt tồn kho (`400 BadRequest` / `Rollback`):**
  Đổi `quantity` của sản phẩm ID `2` thành `999`.  
  *Đối soát SSMS:* Không có hóa đơn rác mới trong `Orders`, tồn kho SP 1 không bị trừ.

- **Kịch bản 3 – Hủy đơn hàng & hoàn trả kho (`200 OK` / `Commit`):**
  Gọi `DELETE /api/Checkout/cancel/{orderId}` với `orderId` vừa tạo ở Kịch bản 1.  
  *Đối soát SSMS:* Đơn hàng bị xóa khỏi `OrderDetails` & `Orders`, tồn kho SP 1 và SP 5 được cộng trả lại đủ.

---

## 📂 6. Cấu trúc Thư mục Bổ sung (Buổi 5)

```text
Mini-SuperMarket-huynhnhuy/
│
├── Lab05_Tiet1_AdoNet/                 # Console App thực hành ADO.NET & Tiết 4 Rollback
│   ├── Exercises/
│   │   └── Bai4_Transaction_Rollback.cs
│   └── Program.cs
│
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AdoProductController.cs     # Tiết 2: Barcode Lookup & DataTable Cache
│   │   ├── CheckoutController.cs       # Tiết 5: POS Checkout & CancelOrder (SqlTransaction)
│   │   └── ReportsController.cs        # Gộp EF Core (quick) + ADO.NET Stored Procedure (Tiết 3)
│   ├── Models/
│   │   ├── CashierRevenueDto.cs        # DTO hứng kết quả sp_GetRevenueByCashier
│   │   └── CheckoutDtos.cs             # DTO giỏ hàng thanh toán POS
│   └── appsettings.json                # DefaultConnection trỏ tới .\SQLEXPRESS
│
└── README.md
```

---

## ✅ 7. Checklist Nghiệm thu Buổi 5

- [x] **Tiết 1:** Kết nối ADO.NET an toàn bằng `using`, dùng `SqlParameter` chống SQL Injection.
- [x] **Tiết 2:** Tra cứu Barcode nhanh qua `SqlDataReader`.
- [x] **Tiết 3:** Tạo và gọi thành công `sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts` với `CommandType.StoredProcedure` và kiểm tra `DBNull.Value`.
- [x] **Tiết 4:** Trình bày chuẩn ACID và kiểm chứng thành công cơ chế `Rollback` trên Console App.
- [x] **Tiết 5:** Hiện thực hóa `POST /api/Checkout` (`Commit` & `Rollback`) và `DELETE /api/Checkout/cancel/{orderId}` hoàn trả tồn kho tự động.

---

## 👨‍💻 8. Tác giả

- **Họ tên sinh viên:** Huỳnh Như Ý
- **Mã sinh viên:** 2124110207
- **Lớp học phần:** CCQ2411F
