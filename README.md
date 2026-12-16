# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 3 – Entity Framework Core, SQL Server, Migration và Seed Data

---

## 🏗️ 1. Giới thiệu dự án

MiniSupermarket System là ứng dụng quản lý siêu thị mini được xây dựng theo mô hình Client – Server, gồm hai project chính:

- **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API chịu trách nhiệm xử lý nghiệp vụ, cung cấp RESTful API và kết nối cơ sở dữ liệu SQL Server thông qua Entity Framework Core.
- **`MiniSupermarket.WinForms` (Frontend):** Ứng dụng Windows Forms cung cấp giao diện quản lý, giao tiếp với Backend thông qua HTTP API.

Ở buổi thực hành này, dự án được nâng cấp từ việc sử dụng dữ liệu In-Memory sang lưu trữ dữ liệu thực tế trong SQL Server. Entity Framework Core được sử dụng để quản lý dữ liệu, thực hiện truy vấn và cập nhật database.

---

## 🛠️ 2. Công nghệ và công cụ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ lập trình | C# |
| Framework | .NET 9 |
| Backend | ASP.NET Core Web API |
| ORM | Entity Framework Core 9 |
| Database | Microsoft SQL Server |
| Database Server | SQL Server Express |
| Migration | EF Core Migrations |
| Authentication | JWT Bearer Authentication |
| API Testing | Swagger UI |
| Frontend | Windows Forms |
| HTTP Communication | HttpClient, System.Net.Http.Json |
| IDE | Visual Studio / Visual Studio Code |

---

## 📂 3. Cấu trúc dự án

```text
Mini-SuperMarket-huynhnhuy/
│
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── CategoriesController.cs
│   │   ├── CustomersController.cs
│   │   └── ...
│   │
│   ├── Data/
│   │   └── SupermarketDbContext.cs
│   │
│   ├── Models/
│   │   ├── Category.cs
│   │   ├── Customer.cs
│   │   ├── Product.cs
│   │   ├── User.cs
│   │   ├── Order.cs
│   │   ├── OrderDetail.cs
│   │   └── ...
│   │
│   ├── Migrations/
│   │   ├── ..._AddRemainingSeedData.cs
│   │   ├── ..._AdjustSeedDataFinal.cs
│   │   └── SupermarketDbContextModelSnapshot.cs
│   │
│   ├── appsettings.json
│   └── Program.cs
│
├── MiniSupermarket.WinForms/
│   ├── FormCategoryManagement.cs
│   ├── FormCustomerManagement.cs
│   └── ...
│
└── README.md
```

---

## 🗄️ 4. Thiết kế và kết nối cơ sở dữ liệu

**Tên database:** `HuynhNhuYMiniSupermarketDb`

**SQL Server:** `.\SQLEXPRESS`

Cấu hình kết nối trong file `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=HuynhNhuYMiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Các bảng dữ liệu

Database gồm 6 bảng chính:

| STT | Tên bảng | Chức năng |
|---|---|---|
| 1 | Categories | Quản lý nhóm hàng hóa |
| 2 | Products | Quản lý sản phẩm |
| 3 | Customers | Quản lý khách hàng |
| 4 | Users | Quản lý tài khoản người dùng |
| 5 | Orders | Quản lý đơn hàng |
| 6 | OrderDetails | Chi tiết đơn hàng |

Các bảng được liên kết bằng khóa chính (Primary Key) và khóa ngoại (Foreign Key) nhằm đảm bảo tính toàn vẹn dữ liệu.

---

## ⚙️ 5. Entity Framework Core và Migration

Dự án sử dụng Entity Framework Core để ánh xạ các lớp Model trong C# thành các bảng trong SQL Server.

### Các chức năng đã thực hiện

- Cấu hình `DbContext` và `DbSet` cho các thực thể.
- Kết nối ứng dụng với SQL Server thông qua Connection String.
- Sử dụng EF Core Migrations để tạo và cập nhật cấu trúc database.
- Quản lý thay đổi dữ liệu khởi tạo bằng Migration.
- Kiểm tra sự đồng bộ giữa Model và Migration Snapshot.
- Sử dụng `SaveChangesAsync()` để lưu các thay đổi xuống database.

### Một số lệnh EF Core thường sử dụng

Kiểm tra công cụ EF Core:

```powershell
dotnet ef --version
```

Tạo Migration:

```powershell
dotnet ef migrations add TenMigration
```

Cập nhật database:

```powershell
dotnet ef database update
```

Kiểm tra trạng thái Migration:

```powershell
dotnet ef migrations list
```

Kiểm tra Model có thay đổi chưa được tạo Migration:

```powershell
dotnet ef migrations has-pending-model-changes
```

---

## 🌱 6. Seed Data – Khởi tạo dữ liệu mẫu

Dự án sử dụng Seed Data để khởi tạo dữ liệu mẫu phục vụ quá trình kiểm thử và phát triển ứng dụng.

### Kết quả dữ liệu

Mỗi bảng trong 6 bảng chính có đúng 15 bản ghi.

| STT | Bảng | Số lượng bản ghi |
|---|---|---:|
| 1 | Categories | 15 |
| 2 | Products | 15 |
| 3 | Customers | 15 |
| 4 | Users | 15 |
| 5 | Orders | 15 |
| 6 | OrderDetails | 15 |
| | **Tổng cộng** | **90** |

### Kiểm tra dữ liệu trong SQL Server

```sql
SELECT 'Categories' AS TableName, COUNT(*) AS Total FROM Categories
UNION ALL
SELECT 'Products', COUNT(*) FROM Products
UNION ALL
SELECT 'Customers', COUNT(*) FROM Customers
UNION ALL
SELECT 'Users', COUNT(*) FROM Users
UNION ALL
SELECT 'Orders', COUNT(*) FROM Orders
UNION ALL
SELECT 'OrderDetails', COUNT(*) FROM OrderDetails;
```

Kết quả mong đợi: mỗi bảng có 15 bản ghi, tổng cộng 90 bản ghi.

**Lưu ý:** Dữ liệu được quản lý thông qua Migration, không cần xóa database hoặc tạo lại toàn bộ bảng khi điều chỉnh Seed Data.

---

## 🚀 7. Các chức năng đã hoàn thành

### 7.1. Quản lý nhóm hàng (Categories)

- Hiển thị danh sách nhóm hàng.
- Tìm kiếm nhóm hàng.
- Xem thông tin nhóm hàng theo ID.
- Thêm nhóm hàng mới.
- Cập nhật thông tin nhóm hàng.
- Xóa nhóm hàng.
- Dữ liệu được truy vấn và lưu trực tiếp trong SQL Server thông qua EF Core.

### 7.2. Quản lý khách hàng (Customers)

- Hiển thị danh sách khách hàng.
- Tìm kiếm khách hàng theo tên hoặc số điện thoại.
- Xem thông tin khách hàng theo ID.
- Thêm khách hàng mới.
- Cập nhật thông tin khách hàng.
- Kiểm tra số điện thoại bị trùng.
- Xóa khách hàng (chỉ Admin).
- Dữ liệu được lưu trữ trực tiếp trong SQL Server.

### 7.3. Phân quyền và bảo mật API

Dự án sử dụng JWT Bearer Authentication để xác thực người dùng và phân quyền truy cập API.

| Vai trò | Quyền |
|---|---|
| Admin | Xem, thêm, sửa, xóa dữ liệu |
| Cashier | Xem, thêm, sửa dữ liệu được cấp quyền |

Các API được bảo vệ bằng `[Authorize]` và `[Authorize(Roles = "...")]`.

---

## 🧪 8. Kiểm thử RESTful API bằng Swagger

Khởi chạy project `MiniSupermarket.API`, sau đó truy cập Swagger UI tại địa chỉ HTTPS được hiển thị trong terminal hoặc Visual Studio.

Các API chính được kiểm thử:

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| GET | `/api/Categories` | Lấy danh sách nhóm hàng |
| GET | `/api/Categories/{id}` | Lấy nhóm hàng theo ID |
| GET | `/api/Categories/search?keyword=...` | Tìm kiếm nhóm hàng |
| POST | `/api/Categories` | Thêm nhóm hàng |
| PUT | `/api/Categories/{id}` | Cập nhật nhóm hàng |
| DELETE | `/api/Categories/{id}` | Xóa nhóm hàng |
| GET | `/api/Customers` | Lấy danh sách khách hàng |
| GET | `/api/Customers/{id}` | Lấy khách hàng theo ID |
| GET | `/api/Customers/search?keyword=...` | Tìm kiếm khách hàng |
| POST | `/api/Customers` | Thêm khách hàng |
| PUT | `/api/Customers/{id}` | Cập nhật khách hàng |
| DELETE | `/api/Customers/{id}` | Xóa khách hàng |

### Các trường hợp kiểm thử

- Kiểm tra lấy danh sách dữ liệu.
- Kiểm tra tìm kiếm theo từ khóa.
- Kiểm tra thêm mới dữ liệu hợp lệ.
- Kiểm tra không cho phép số điện thoại khách hàng bị trùng.
- Kiểm tra cập nhật dữ liệu.
- Kiểm tra xóa dữ liệu theo quyền Admin.
- Kiểm tra các trường hợp không tìm thấy dữ liệu.
- Kiểm tra dữ liệu sau khi thao tác có được lưu xuống SQL Server hay không.

---

## ▶️ 9. Hướng dẫn chạy dự án

### Bước 1: Chuẩn bị SQL Server

- Khởi động SQL Server Express.
- Đảm bảo instance `.\SQLEXPRESS` hoạt động.
- Kiểm tra database `HuynhNhuYMiniSupermarketDb`.

### Bước 2: Cập nhật Database

Mở Terminal tại thư mục chứa solution và chạy:

```powershell
dotnet ef database update --project .\MiniSupermarket.API\MiniSupermarket.API.csproj --startup-project .\MiniSupermarket.API\MiniSupermarket.API.csproj
```

### Bước 3: Khởi chạy Backend

```powershell
dotnet run --project .\MiniSupermarket.API\MiniSupermarket.API.csproj
```

### Bước 4: Kiểm thử API

Mở Swagger UI theo địa chỉ HTTPS mà ứng dụng hiển thị.

Thực hiện đăng nhập, lấy JWT Token và nhấn **Authorize** để kiểm thử các API cần xác thực.

### Bước 5: Khởi chạy WinForms

Mở project `MiniSupermarket.WinForms` trong Visual Studio và chạy ứng dụng.

Đảm bảo `BaseAddress` trong WinForms trùng với địa chỉ API đang chạy.

---

## 📌 10. Kết quả đạt được

Sau khi hoàn thành bài thực hành Buổi 3:

- Kết nối thành công ASP.NET Core Web API với SQL Server.
- Sử dụng Entity Framework Core để truy vấn và thao tác dữ liệu.
- Thực hiện quản lý cấu trúc database bằng Migration.
- Khởi tạo và kiểm soát Seed Data.
- Đảm bảo 6 bảng dữ liệu có đúng 15 bản ghi mỗi bảng.
- Chuyển chức năng Categories và Customers từ dữ liệu In-Memory sang database thực tế.
- Kiểm thử các API CRUD và Search bằng Swagger.
- Áp dụng JWT Authentication và phân quyền Admin/Cashier.

---

## 👨‍💻 11. Thông tin sinh viên

- **Họ tên:** Huỳnh Như Ý
- **Mã sinh viên:** 2124110207
- **Lớp học phần:** CCQ2411F
- **Môn học:** Lập trình Ứng dụng .NET Core
