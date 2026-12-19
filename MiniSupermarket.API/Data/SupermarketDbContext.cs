
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với SQL Server
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(
            DbContextOptions<SupermarketDbContext> options)
            : base(options)
        {
        }

        // Khai báo 6 bảng dữ liệu
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // Cấu hình dữ liệu và các ràng buộc
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình Unique Index
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.CategoryName)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Barcode)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.PhoneNumber)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderCode)
                .IsUnique();

            // Data Seeding: Hai danh mục của SafeFood
            modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Thịt heo VietGAP", Description = "Ba rọi, nạc vai, nạc dăm, sườn non heo sạch đạt chuẩn VietGAP" },
            new Category { CategoryId = 2, CategoryName = "Thịt heo hữu cơ & Thảo mộc", Description = "Thịt heo nuôi thảo mộc, thịt heo hữu cơ không tăng trọng" },
            new Category { CategoryId = 3, CategoryName = "Thịt heo xay & Cắt sẵn", Description = "Thịt heo xay sẵn, thịt kho cắt miếng, xương ống, chân giò chặt sẵn" },
            new Category { CategoryId = 4, CategoryName = "Thịt bò tươi nội địa", Description = "Thăn nội, thăn ngoại, bắp bò, nạm bò, gân bò tươi mỗi ngày" },
            new Category { CategoryId = 5, CategoryName = "Thịt bò nhập khẩu", Description = "Ba chỉ bò Mỹ, lõi nạc vai bò Úc, thăn bò cắt lát lẩu nướng" },
            new Category { CategoryId = 6, CategoryName = "Thịt gà ta & Gà thả vườn", Description = "Gà ta nguyên con, gà làm sạch, gà mái dầu, gà trống tơ" },
            new Category { CategoryId = 7, CategoryName = "Thịt gà công nghiệp pha lốc", Description = "Ức gà phi lê, đùi góc tư, cánh gà, chân gà, lòng mề gà sạch" },
            new Category { CategoryId = 8, CategoryName = "Thịt vịt & Gia cầm khác", Description = "Vịt cỏ làm sạch, ức vịt, đùi vịt, chim cút, thịt ngan tươi" },
            new Category { CategoryId = 9, CategoryName = "Thịt tươi tẩm ướp sẵn", Description = "Sườn cốt lết ướp mật ong, thịt ba rọi ướp nướng, gà ướp sả ớt" },
            new Category { CategoryId = 10, CategoryName = "Thịt đông lạnh cấp đông sâu", Description = "Thịt heo, thịt bò, thịt gà cấp đông chuẩn nhiệt độ bảo quản" },
            new Category { CategoryId = 11, CategoryName = "Trứng gà tươi", Description = "Trứng gà ta, trứng gà công nghiệp, trứng gà so, trứng gà ác" },
            new Category { CategoryId = 12, CategoryName = "Trứng vịt & Trứng cút tươi", Description = "Trứng vịt thả đồng, trứng vịt lộn, trứng cút tươi đóng vỉ" },
            new Category { CategoryId = 13, CategoryName = "Trứng dinh dưỡng & Hữu cơ", Description = "Trứng gà Omega-3, trứng gà Vitamin E, trứng gà hữu cơ chuẩn sạch" },
            new Category { CategoryId = 14, CategoryName = "Trứng chế biến sẵn", Description = "Trứng muối, trứng bắc thảo, trứng gà nướng, trứng cút luộc bóc vỏ" },
            new Category { CategoryId = 15, CategoryName = "Combo Thịt & Trứng tiết kiệm", Description = "Combo bữa ăn gia đình kết hợp thịt sạch và vỉ trứng tươi theo ngày" }
            );

            // Data Seeding: Sản phẩm SafeFood
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "SF0001", ProductName = "Thịt ba rọi heo VietGAP", Price = 185000, StockQuantity = 50, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "SF0002", ProductName = "Thịt nạc vai heo VietGAP", Price = 160000, StockQuantity = 40, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "SF0003", ProductName = "Thịt heo hữu cơ thảo mộc", Price = 220000, StockQuantity = 30, CategoryId = 2 },
                new Product { ProductId = 4, Barcode = "SF0004", ProductName = "Thịt heo xay nguyên chất", Price = 145000, StockQuantity = 35, CategoryId = 3 },
                //new Product { ProductId = 5, Barcode = "SF0005", ProductName = "Sườn non heo sạch", Price = 195000, StockQuantity = 25, CategoryId = 1 },
                new Product { ProductId = 6, Barcode = "SF0006", ProductName = "Thăn bò tươi nội địa", Price = 280000, StockQuantity = 20, CategoryId = 4 },
                new Product { ProductId = 7, Barcode = "SF0007", ProductName = "Ba chỉ bò Mỹ nhập khẩu", Price = 320000, StockQuantity = 18, CategoryId = 5 },
                new Product { ProductId = 8, Barcode = "SF0008", ProductName = "Gà ta làm sạch", Price = 145000, StockQuantity = 22, CategoryId = 6 },
                //new Product { ProductId = 9, Barcode = "SF0009", ProductName = "Ức gà phi lê", Price = 110000, StockQuantity = 40, CategoryId = 7 },
                new Product { ProductId = 10, Barcode = "SF0010", ProductName = "Vịt cỏ làm sạch", Price = 175000, StockQuantity = 15, CategoryId = 8 },
                //new Product { ProductId = 11, Barcode = "SF0011", ProductName = "Sườn heo ướp mật ong", Price = 205000, StockQuantity = 20, CategoryId = 9 },
                new Product { ProductId = 12, Barcode = "SF0012", ProductName = "Thịt bò cấp đông", Price = 250000, StockQuantity = 25, CategoryId = 10 },
                new Product { ProductId = 13, Barcode = "SF0013", ProductName = "Trứng gà ta (vỉ 10 quả)", Price = 38000, StockQuantity = 60, CategoryId = 11 },
                new Product { ProductId = 14, Barcode = "SF0014", ProductName = "Trứng vịt tươi (vỉ 10 quả)", Price = 42000, StockQuantity = 45, CategoryId = 12 },
                new Product { ProductId = 15, Barcode = "SF0015", ProductName = "Trứng cút tươi (vỉ 30 quả)", Price = 30000, StockQuantity = 50, CategoryId = 12 },
                new Product { ProductId = 16, Barcode = "SF0016", ProductName = "Trứng gà Omega-3", Price = 55000, StockQuantity = 35, CategoryId = 13 },
                new Product { ProductId = 17, Barcode = "SF0017", ProductName = "Trứng muối (hộp 6 quả)", Price = 48000, StockQuantity = 25, CategoryId = 14 },
                new Product { ProductId = 18, Barcode = "SF0018", ProductName = "Combo thịt heo và trứng gà", Price = 220000, StockQuantity = 12, CategoryId = 15 }
            );

            // Data Seeding: Customers
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0900000001", Address = "Quận 1, TP.HCM", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị Bình", PhoneNumber = "0900000002", Address = "Quận 3, TP.HCM", RewardPoints = 250, MembershipRank = "Vàng" },
                new Customer { CustomerId = 3, CustomerName = "Lê Minh Cường", PhoneNumber = "0900000003", Address = "Thủ Đức, TP.HCM", RewardPoints = 80, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Thị Dung", PhoneNumber = "0900000004", Address = "Quận 7, TP.HCM", RewardPoints = 500, MembershipRank = "Kim cương" },
                new Customer { CustomerId = 5, CustomerName = "Hoàng Văn Em", PhoneNumber = "0900000005", Address = "Bình Thạnh, TP.HCM", RewardPoints = 160, MembershipRank = "Bạc" },
                new Customer { CustomerId = 6, CustomerName = "Vũ Thị Giang", PhoneNumber = "0900000006", Address = "Gò Vấp, TP.HCM", RewardPoints = 320, MembershipRank = "Vàng" },
                new Customer { CustomerId = 7, CustomerName = "Đặng Quốc Huy", PhoneNumber = "0900000007", Address = "Tân Bình, TP.HCM", RewardPoints = 40, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Ngọc Lan", PhoneNumber = "0900000008", Address = "Phú Nhuận, TP.HCM", RewardPoints = 600, MembershipRank = "Kim cương" },
                new Customer { CustomerId = 9, CustomerName = "Đỗ Thành Nam", PhoneNumber = "0900000009", Address = "Quận 5, TP.HCM", RewardPoints = 210, MembershipRank = "Vàng" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thị Oanh", PhoneNumber = "0900000010", Address = "Quận 10, TP.HCM", RewardPoints = 90, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 11, CustomerName = "Dương Minh Phúc", PhoneNumber = "0900000011", Address = "Quận 12, TP.HCM", RewardPoints = 180, MembershipRank = "Bạc" },
                new Customer { CustomerId = 12, CustomerName = "Hồ Thị Quỳnh", PhoneNumber = "0900000012", Address = "Nhà Bè, TP.HCM", RewardPoints = 450, MembershipRank = "Vàng" },
                new Customer { CustomerId = 13, CustomerName = "Mai Quốc Thắng", PhoneNumber = "0900000013", Address = "Bình Chánh, TP.HCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 14, CustomerName = "Phan Thị Uyên", PhoneNumber = "0900000014", Address = "Hóc Môn, TP.HCM", RewardPoints = 700, MembershipRank = "Kim cương" },
                new Customer { CustomerId = 15, CustomerName = "Cao Văn Việt", PhoneNumber = "0900000015", Address = "Củ Chi, TP.HCM", RewardPoints = 275, MembershipRank = "Vàng" }
            );

            // Data Seeding: Users
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "123456", FullName = "Quản trị viên", Role = "Admin", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
                new User { UserId = 2, Username = "cashier", PasswordHash = "123456", FullName = "Nhân viên thu ngân", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 2) },
                new User { UserId = 3, Username = "cashier01", PasswordHash = "123456", FullName = "Nguyễn Văn An", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 3) },
                new User { UserId = 4, Username = "cashier02", PasswordHash = "123456", FullName = "Trần Thị Bình", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 4) },
                new User { UserId = 5, Username = "cashier03", PasswordHash = "123456", FullName = "Lê Minh Cường", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 5) },
                new User { UserId = 6, Username = "cashier04", PasswordHash = "123456", FullName = "Phạm Thị Dung", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 6) },
                new User { UserId = 7, Username = "cashier05", PasswordHash = "123456", FullName = "Hoàng Văn Em", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 7) },
                new User { UserId = 8, Username = "cashier06", PasswordHash = "123456", FullName = "Vũ Thị Giang", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 8) },
                new User { UserId = 9, Username = "cashier07", PasswordHash = "123456", FullName = "Đặng Quốc Huy", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 9) },
                new User { UserId = 10, Username = "cashier08", PasswordHash = "123456", FullName = "Bùi Ngọc Lan", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 10) },
                new User { UserId = 11, Username = "cashier09", PasswordHash = "123456", FullName = "Đỗ Thành Nam", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 11) },
                new User { UserId = 12, Username = "cashier10", PasswordHash = "123456", FullName = "Ngô Thị Oanh", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 12) },
                new User { UserId = 13, Username = "cashier11", PasswordHash = "123456", FullName = "Dương Minh Phúc", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 13) },
                new User { UserId = 14, Username = "cashier12", PasswordHash = "123456", FullName = "Hồ Thị Quỳnh", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 14) },
                new User { UserId = 15, Username = "cashier13", PasswordHash = "123456", FullName = "Mai Quốc Thắng", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 15) },
                // Bổ sung tài khoản kiểm thử phân quyền Buổi 4 (Admin / Warehouse)
                new User { UserId = 16, Username = "admin01", PasswordHash = "123456", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true, CreatedAt = new DateTime(2026, 1, 16) },
                new User { UserId = 17, Username = "admin02", PasswordHash = "123456", FullName = "Trần Giám Đốc", Role = "Admin", IsActive = true, CreatedAt = new DateTime(2026, 1, 17) },
                new User { UserId = 18, Username = "ware01", PasswordHash = "123456", FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 18) },
                new User { UserId = 19, Username = "ware02", PasswordHash = "123456", FullName = "Bùi Kiểm Kê", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 19) },
                new User { UserId = 20, Username = "ware03", PasswordHash = "123456", FullName = "Dương Thủ Kho", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 20) },
                new User { UserId = 21, Username = "ware04", PasswordHash = "123456", FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 21) },
                new User { UserId = 22, Username = "admin_backup", PasswordHash = "123456", FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true, CreatedAt = new DateTime(2026, 1, 22) },
                new User { UserId = 23, Username = "ware05", PasswordHash = "123456", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 23) },
                new User { UserId = 24, Username = "supervisor", PasswordHash = "123456", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true, CreatedAt = new DateTime(2026, 1, 24) }
            );

            // Data Seeding: Orders
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "SFORD001", CustomerId = 1, UserId = 1, OrderDate = new DateTime(2026, 12, 1), TotalItems = 2, TotalAmount = 370000, DiscountAmount = 0, FinalAmount = 370000, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 2, OrderCode = "SFORD002", CustomerId = 2, UserId = 2, OrderDate = new DateTime(2026, 12, 2), TotalItems = 1, TotalAmount = 160000, DiscountAmount = 10000, FinalAmount = 150000, PaymentMethod = "Chuyển khoản", Status = "Completed" },
                new Order { OrderId = 3, OrderCode = "SFORD003", CustomerId = 3, UserId = 3, OrderDate = new DateTime(2026, 12, 3), TotalItems = 3, TotalAmount = 114000, DiscountAmount = 0, FinalAmount = 114000, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 4, OrderCode = "SFORD004", CustomerId = 4, UserId = 4, OrderDate = new DateTime(2026, 12, 4), TotalItems = 2, TotalAmount = 640000, DiscountAmount = 40000, FinalAmount = 600000, PaymentMethod = "Chuyển khoản", Status = "Completed" },
                new Order { OrderId = 5, OrderCode = "SFORD005", CustomerId = 5, UserId = 5, OrderDate = new DateTime(2026, 12, 5), TotalItems = 1, TotalAmount = 145000, DiscountAmount = 0, FinalAmount = 145000, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 6, OrderCode = "SFORD006", CustomerId = 6, UserId = 6, OrderDate = new DateTime(2026, 12, 6), TotalItems = 2, TotalAmount = 290000, DiscountAmount = 20000, FinalAmount = 270000, PaymentMethod = "Chuyển khoản", Status = "Completed" },
                new Order { OrderId = 7, OrderCode = "SFORD007", CustomerId = 7, UserId = 7, OrderDate = new DateTime(2026, 12, 7), TotalItems = 1, TotalAmount = 320000, DiscountAmount = 0, FinalAmount = 320000, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 8, OrderCode = "SFORD008", CustomerId = 8, UserId = 8, OrderDate = new DateTime(2026, 12, 8), TotalItems = 2, TotalAmount = 76000, DiscountAmount = 6000, FinalAmount = 70000, PaymentMethod = "Chuyển khoản", Status = "Completed" },
                new Order { OrderId = 9, OrderCode = "SFORD009", CustomerId = 9, UserId = 9, OrderDate = new DateTime(2026, 12, 9), TotalItems = 3, TotalAmount = 126000, DiscountAmount = 0, FinalAmount = 126000, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 10, OrderCode = "SFORD010", CustomerId = 10, UserId = 10, OrderDate = new DateTime(2026, 12, 10), TotalItems = 1, TotalAmount = 55000, DiscountAmount = 5000, FinalAmount = 50000, PaymentMethod = "Chuyển khoản", Status = "Completed" },
                new Order { OrderId = 11, OrderCode = "SFORD011", CustomerId = 11, UserId = 11, OrderDate = new DateTime(2026, 12, 11), TotalItems = 2, TotalAmount = 96000, DiscountAmount = 0, FinalAmount = 96000, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 12, OrderCode = "SFORD012", CustomerId = 12, UserId = 12, OrderDate = new DateTime(2026, 12, 12), TotalItems = 1, TotalAmount = 280000, DiscountAmount = 20000, FinalAmount = 260000, PaymentMethod = "Chuyển khoản", Status = "Completed" },
                new Order { OrderId = 13, OrderCode = "SFORD013", CustomerId = 13, UserId = 13, OrderDate = new DateTime(2026, 12, 13), TotalItems = 2, TotalAmount = 60000, DiscountAmount = 0, FinalAmount = 60000, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 14, OrderCode = "SFORD014", CustomerId = 14, UserId = 14, OrderDate = new DateTime(2026, 12, 14), TotalItems = 1, TotalAmount = 175000, DiscountAmount = 5000, FinalAmount = 170000, PaymentMethod = "Chuyển khoản", Status = "Completed" },
                new Order { OrderId = 15, OrderCode = "SFORD015", CustomerId = 15, UserId = 15, OrderDate = new DateTime(2026, 12, 15), TotalItems = 1, TotalAmount = 220000, DiscountAmount = 30000, FinalAmount = 190000, PaymentMethod = "Tiền mặt", Status = "Completed" }
            );

            // Data Seeding: OrderDetails
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 185000, SubTotal = 370000 },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 160000, SubTotal = 160000 },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 13, Quantity = 3, UnitPrice = 38000, SubTotal = 114000 },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 7, Quantity = 2, UnitPrice = 320000, SubTotal = 640000 },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 4, Quantity = 1, UnitPrice = 145000, SubTotal = 145000 },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 8, Quantity = 2, UnitPrice = 145000, SubTotal = 290000 },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 1, UnitPrice = 320000, SubTotal = 320000 },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 13, Quantity = 2, UnitPrice = 38000, SubTotal = 76000 },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 14, Quantity = 3, UnitPrice = 42000, SubTotal = 126000 },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 16, Quantity = 1, UnitPrice = 55000, SubTotal = 55000 },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 17, Quantity = 2, UnitPrice = 48000, SubTotal = 96000 },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 6, Quantity = 1, UnitPrice = 280000, SubTotal = 280000 },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 15, Quantity = 2, UnitPrice = 30000, SubTotal = 60000 },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 10, Quantity = 1, UnitPrice = 175000, SubTotal = 175000 },
                new OrderDetail
                {
                    OrderDetailId = 15,
                    OrderId = 15,
                    ProductId = 3,
                    Quantity = 1,
                    UnitPrice = 220000,
                    SubTotal = 220000
                }
                //new OrderDetail { OrderDetailId = 16, OrderId = 15, ProductId = 2, Quantity = 1, UnitPrice = 160000, SubTotal = 160000 }
            );
        }
    }
}
