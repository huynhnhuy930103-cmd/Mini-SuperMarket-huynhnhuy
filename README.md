# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 4 – Thiết kế Kiến trúc Giao diện WinForms Shell (`Sidebar & Main Workspace`), Điều hướng Phân quyền (`Admin / Cashier / Warehouse`) & Bổ sung RESTful API

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án gồm 2 project độc lập trong cùng một Solution:

* **`MiniSupermarket.API` (Backend – .NET 9.0):** ASP.NET Core Web API sử dụng Entity Framework Core + SQL Server (`HuynhNhuYMiniSupermarketDb`) và xác thực **JWT Bearer Token** kết hợp phân quyền **RBAC (`[Authorize(Roles = "...")]`)**.
* **`MiniSupermarket.WinForms` (Frontend Client – .NET Framework 4.7.2):** Ứng dụng Windows Forms thiết kế theo mô hình **Single-Form Shell Architecture** (`FormMainShell`), nhúng động các Form con (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`) vào `panelMainContent`.

---

## 🧭 2. Kiến trúc Giao diện `FormMainShell`

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│                                FormMainShell                                │
├────────────────────┬────────────────────────────────────────────────────────┤
│ panelSidebar       │ panelTopHeader (lblTitle & lblUserInfo)                │
│ (Width = 230)      ├────────────────────────────────────────────────────────┤
│ - Logo MiniMart    │                                                        │
│ - btnPOS           │ panelMainContent                                       │
│ - btnCategory      │ (Dock = Fill)                                          │
│ - btnProduct       │                                                        │
│ - btnCustomer      │ [Vùng nhúng động các Form con nghiệp vụ]               │
│ - btnReports       │ (FormPOS / FormCategoryManagement /                    │
│ - btnUserManage    │  FormProductManagement / FormCustomerManagement /      │
│ ────────────────── │  FormQuickReport / FormUserManagement)                 │
│ - panelUserFooter  │                                                        │
│   (btnLogout)      │                                                        │
└────────────────────┴────────────────────────────────────────────────────────┘
```

* **Luồng khởi chạy (`Program.cs`):** Mở `FormLogin` → Xác thực qua `POST /api/auth/login` → Lưu thông tin phiên vào `SessionManager` → Mở `FormMainShell` → Khi nhấn **Đăng xuất**, xóa sạch `SessionManager` và quay lại `FormLogin`.
* **Phân quyền hai lớp (Defense-in-Depth):**
  1. **Lớp giao diện (`ApplyRolePermissions`):** Ẩn/hiện các nút trên `panelSidebar` theo `SessionManager.CurrentRole`.
  2. **Lớp logic (Action-level):** Kiểm tra lại vai trò ngay trong từng sự kiện `Click` (đặc biệt `btnReports_Click` và `btnUserManage_Click` chặn mọi vai trò khác `Admin`).
  3. **Lớp Backend (API):** Bảo vệ bằng `[Authorize(Roles = "...")]` trên từng Controller/Action.

---

## 📂 3. Danh sách các Form con động & Chức năng

| Form | Chức năng chính | API sử dụng |
| :--- | :--- | :--- |
| `FormPOS` | Quét/nhập mã vạch (Enter), giỏ hàng, tra cứu khách hàng theo SĐT, tính tiền thừa, thanh toán nhanh (F9), hủy giỏ | `GET /api/products/barcode/{barcode}`<br>`GET /api/customers/phone/{phone}`<br>`POST /api/orders/checkout` |
| `FormCategoryManagement` | CRUD & tìm kiếm danh mục nhóm hàng (chỉ Admin được xóa) | `/api/categories` |
| `FormProductManagement` | Tìm theo mã vạch/tên, lọc theo nhóm hàng, CRUD sản phẩm & tồn kho | `/api/products`, `/api/categories` |
| `FormCustomerManagement` | CRUD & tìm kiếm khách hàng thân thiết, tích điểm (chỉ Admin được xóa) | `/api/customers` |
| `FormQuickReport` | Chọn ngày xem báo cáo, 3 thẻ KPI (Tổng hóa đơn, Tổng doanh thu, Mặt hàng bán chạy nhất) & bảng chi tiết hóa đơn | `GET /api/reports/quick?date=...` |
| `FormUserManagement` | Danh sách tài khoản, thêm tài khoản mới (Admin/Cashier/Warehouse), đặt lại mật khẩu, khóa/mở khóa tài khoản | `/api/users`, `/api/users/{id}/reset-password`, `/api/users/{id}/toggle-lock` |

---

## 🔐 4. Bảng Phân quyền 3 Vai trò (RBAC)

| Vai trò (`Role`) | Form khởi chạy mặc định | Các Form được cấp phép mở | Quyền hạn bị ngăn chặn tuyệt đối |
| :--- | :--- | :--- | :--- |
| **Admin** | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement` | Không bị chặn (Toàn quyền hệ thống) |
| **Cashier** | `FormPOS` | `FormPOS`, `FormCustomerManagement` | Quản lý kho/sản phẩm, sửa giá, xóa khách hàng/danh mục, xem báo cáo doanh thu, quản lý tài khoản |
| **Warehouse** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, quản lý khách hàng, xóa danh mục, xem báo cáo doanh thu, quản lý tài khoản |

### Tài khoản mẫu kiểm thử (mật khẩu mặc định: `123456`)

Dữ liệu đã được seed vào bảng `Users` thông qua EF Core Migration `Buoi4SeedUsersAndWalkInOrder`:

* **Admin:** `admin`, `admin01`, `admin02`, `admin_backup`, `supervisor`
* **Cashier:** `cashier`, `cashier01` → `cashier13`
* **Warehouse:** `ware01` → `ware05`

---

## 🌐 5. Danh sách API Endpoints (`https://localhost:7162/api/`)

| Nhóm | Method & Route | Quyền truy cập |
| :--- | :--- | :--- |
| Auth | `POST /api/auth/login` | Public (kiểm tra `Users` trong DB & trạng thái `IsActive`) |
| Categories | `GET /api/categories`, `GET /{id}`, `GET /search` | Authenticated |
| Categories | `POST /api/categories`, `PUT /{id}` | `Admin`, `Warehouse` |
| Categories | `DELETE /api/categories/{id}` | `Admin` |
| Products | `GET /api/products`, `GET /{id}`, `GET /barcode/{barcode}`, `GET /search` | `Admin`, `Warehouse`, `Cashier` |
| Products | `POST`, `PUT /{id}`, `DELETE /{id}` | `Admin`, `Warehouse` |
| Customers | `GET`, `GET /{id}`, `GET /phone/{phone}`, `GET /search`, `POST`, `PUT /{id}` | `Admin`, `Cashier` |
| Customers | `DELETE /api/customers/{id}` | `Admin` |
| Orders | `GET /api/orders`, `POST /api/orders/checkout` (có EF Transaction, trừ tồn kho, cộng điểm) | `Admin`, `Cashier` |
| Users | `GET`, `POST`, `PUT /{id}/reset-password`, `PUT /{id}/toggle-lock` | `Admin` |
| Reports | `GET /api/reports/quick?date=yyyy-MM-dd` | `Admin` |

---

## 📂 6. Cấu trúc Solution

```text
Mini-SuperMarket-huynhnhuy/
│
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   ├── CustomersController.cs
│   │   ├── OrdersController.cs
│   │   ├── ProductsController.cs
│   │   ├── ReportsController.cs
│   │   └── UsersController.cs
│   ├── Data/SupermarketDbContext.cs
│   ├── Migrations/
│   ├── Models/
│   └── Program.cs
│
├── MiniSupermarket.WinForms/
│   ├── Models/Dtos.cs
│   ├── SessionManager.cs
│   ├── Program.cs
│   ├── FormLogin.cs
│   ├── FormMainShell.cs / .Designer.cs
│   ├── FormPOS.cs / .Designer.cs
│   ├── FormProductManagement.cs / .Designer.cs
│   ├── FormCategoryManagement.cs
│   ├── FormCustomerManagement.cs
│   ├── FormQuickReport.cs / .Designer.cs
│   └── FormUserManagement.cs / .Designer.cs
│
└── README.md
```

---

## 🚀 7. Hướng dẫn Chạy và Kiểm thử

1. Đảm bảo SQL Server (`.\SQLEXPRESS`) đang chạy và database đã cập nhật migration:
   ```powershell
   dotnet ef database update --project MiniSupermarket.API\MiniSupermarket.API.csproj --startup-project MiniSupermarket.API\MiniSupermarket.API.csproj
   ```
2. Mở tệp `Mini-SuperMarket-huynhnhuy.sln` bằng Visual Studio.
3. Nhấp chuột phải vào Solution → **Properties** → **Multiple startup projects** → chọn `Start` cho cả **`MiniSupermarket.API`** và **`MiniSupermarket.WinForms`**.
4. Nhấn **F5** để khởi chạy đồng thời API (`https://localhost:7162/swagger`) và ứng dụng WinForms.
5. Đăng nhập lần lượt bằng `admin01`, `cashier01`, `ware01` (mật khẩu `123456`) để kiểm chứng giao diện và phân quyền RBAC.

---

## 👨‍💻 8. Tác giả

* **Họ tên sinh viên:** Huỳnh Như Ý
* **Mã sinh viên:** 2124110207
* **Lớp học phần:** CCQ2411F
