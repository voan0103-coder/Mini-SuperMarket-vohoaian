using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu MySQL/MariaDB (6 bảng cốt lõi)
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options)
        {
        }

        // Khai báo đủ 6 DbSet ánh xạ 6 bảng trong MiniSupermarketDb
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Cấu hình Unique Index cho các trường định danh nghiệp vụ duy nhất
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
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

            // 2. Cấu hình kiểu dữ liệu decimal(18,2) và giá trị mặc định
            modelBuilder.Entity<User>()
                .Property(u => u.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<Customer>()
                .Property(c => c.RewardPoints)
                .HasDefaultValue(0);

            modelBuilder.Entity<Customer>()
                .Property(c => c.MembershipRank)
                .HasDefaultValue("Chuẩn");

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.SubTotal).HasColumnType("decimal(18,2)");
                entity.Property(o => o.DiscountAmount).HasColumnType("decimal(18,2)");
                entity.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.Property(od => od.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(od => od.DiscountAmount).HasColumnType("decimal(18,2)");
                entity.Property(od => od.LineTotal).HasColumnType("decimal(18,2)");
            });

            // 3. Thiết lập quan hệ khóa ngoại 1-N với DeleteBehavior.Restrict để bảo toàn dữ liệu lịch sử bán hàng
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================================================================
            // 4. DATA SEEDING: 15 BẢN GHI MỖI BẢNG x 6 BẢNG = 90 BẢN GHI NHẤT QUÁN
            // =========================================================================

            // 4.1. Bảng Users (15 bản ghi: 3 Admin + 12 Cashier; PasswordHash PBKDF2-HMAC-SHA512 V3 cố định cho mật khẩu kiểm thử "123456")
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "AQAAAAIAAYagAAAAENzHELQJgBDjaF1rMyQA92F+eLU4nDvY6/XYT4uFE3/7mwn+PhJIO6JaJklt5y8eGw==", FullName = "Võ Hoài Ân", Role = "Admin", PhoneNumber = "0901000001", IsActive = true, CreatedAt = new DateTime(2026, 1, 10, 8, 0, 0) },
                new User { UserId = 2, Username = "admin_quanly", PasswordHash = "AQAAAAIAAYagAAAAEHITQl9JrNSPDB7PI+0cWvq3ge9lep9syeS9ViWAN/a12M8ouHmPcuQidaHnuGP+sQ==", FullName = "Nguyễn Minh Quân", Role = "Admin", PhoneNumber = "0901000002", IsActive = true, CreatedAt = new DateTime(2026, 1, 10, 8, 15, 0) },
                new User { UserId = 3, Username = "admin_kho", PasswordHash = "AQAAAAIAAYagAAAAEHtTrKr/LVOUNRYUiJCisxUhkrmTzsNtfBOg91cwS5SqCwJYHPsp7w3oULN/qglygQ==", FullName = "Trần Hoàng Phúc", Role = "Admin", PhoneNumber = "0901000003", IsActive = true, CreatedAt = new DateTime(2026, 1, 10, 8, 30, 0) },
                new User { UserId = 4, Username = "cashier", PasswordHash = "AQAAAAIAAYagAAAAEIEb3AzANPJ6pSdiJlOXsma+kocooNoKgHZkYAkY6bKVL+gkAcz02cM9B5wmVLXuNg==", FullName = "Lê Thị Thu Ngân", Role = "Cashier", PhoneNumber = "0901000004", IsActive = true, CreatedAt = new DateTime(2026, 1, 12, 8, 0, 0) },
                new User { UserId = 5, Username = "cashier02", PasswordHash = "AQAAAAIAAYagAAAAEHwMOkG6OdlTzXfG/2nAXOxapjtk7FD1lDhXqFlKaX2eetdjiu5n0/v013i8jWfm5g==", FullName = "Phạm Gia Huy", Role = "Cashier", PhoneNumber = "0901000005", IsActive = true, CreatedAt = new DateTime(2026, 1, 12, 8, 30, 0) },
                new User { UserId = 6, Username = "cashier03", PasswordHash = "AQAAAAIAAYagAAAAEDnfo+/V3i1pxIFJbL0NZlHdA3UjKDT9fnUhFElX25wfGXLe6PczcT4ZBKgC9C/N1Q==", FullName = "Đặng Ngọc Mai", Role = "Cashier", PhoneNumber = "0901000006", IsActive = true, CreatedAt = new DateTime(2026, 1, 13, 8, 0, 0) },
                new User { UserId = 7, Username = "cashier04", PasswordHash = "AQAAAAIAAYagAAAAEBNWHbfd95yfoMzxbB8DRKtfhW+ce7Ddmf7/H8cduKvXHu3m0tvpLQa70X/rnOeFEA==", FullName = "Hoàng Quốc Bảo", Role = "Cashier", PhoneNumber = "0901000007", IsActive = true, CreatedAt = new DateTime(2026, 1, 13, 8, 30, 0) },
                new User { UserId = 8, Username = "cashier05", PasswordHash = "AQAAAAIAAYagAAAAEIG7BTVAoCb8g0lwKuyxwF6izK1MzP1thNfYfW3yRn74//uD4ds/3sYSRDypxCsNjA==", FullName = "Vũ Thanh Thảo", Role = "Cashier", PhoneNumber = "0901000008", IsActive = true, CreatedAt = new DateTime(2026, 1, 14, 8, 0, 0) },
                new User { UserId = 9, Username = "cashier06", PasswordHash = "AQAAAAIAAYagAAAAEP0AJFfZHMDusPgah7UpRkC7TvCwfsj+Pmd/h1ncne79pTjOxfX239clmufXp/o81A==", FullName = "Bùi Tuấn Kiệt", Role = "Cashier", PhoneNumber = "0901000009", IsActive = true, CreatedAt = new DateTime(2026, 1, 14, 8, 30, 0) },
                new User { UserId = 10, Username = "cashier07", PasswordHash = "AQAAAAIAAYagAAAAEIsNr/06Q8oJ19AvKIVdM04k7g/d+fkKTFaxNeUMe19vgR6AYZZbRfzpoJm1xOfdQw==", FullName = "Đỗ Khánh Linh", Role = "Cashier", PhoneNumber = "0901000010", IsActive = true, CreatedAt = new DateTime(2026, 1, 15, 8, 0, 0) },
                new User { UserId = 11, Username = "cashier08", PasswordHash = "AQAAAAIAAYagAAAAEIHT1kRsU1MGpPc89Y2mpKxNwFK0oa5wpXdzbo7mgyYUSHoSzoHdB2ttrns+N56MRg==", FullName = "Ngô Đức Trọng", Role = "Cashier", PhoneNumber = "0901000011", IsActive = true, CreatedAt = new DateTime(2026, 1, 15, 8, 30, 0) },
                new User { UserId = 12, Username = "cashier09", PasswordHash = "AQAAAAIAAYagAAAAEJL56mDMOTkO/Dg6dYMuPP7vOXhVsRldKw49k2IeShQdJPzAIC+UbVlbTHXGJlEs1g==", FullName = "Lý Bảo Châu", Role = "Cashier", PhoneNumber = "0901000012", IsActive = true, CreatedAt = new DateTime(2026, 1, 16, 8, 0, 0) },
                new User { UserId = 13, Username = "cashier10", PasswordHash = "AQAAAAIAAYagAAAAEJ/jfVX0Ae2olYb9mVso3RyrV7iW1FS/nJNtQbPP1bu/12PzXjy3z4QAMVN7icg4sw==", FullName = "Dương Minh Khôi", Role = "Cashier", PhoneNumber = "0901000013", IsActive = true, CreatedAt = new DateTime(2026, 1, 16, 8, 30, 0) },
                new User { UserId = 14, Username = "cashier11", PasswordHash = "AQAAAAIAAYagAAAAEJHBSLjeIJ94IyX0K0NDGcL7Ze7p9XgYePUBPwCP+B6VlUPbTew5Z6LET5yeZB/ILA==", FullName = "Trịnh Phương Anh", Role = "Cashier", PhoneNumber = "0901000014", IsActive = true, CreatedAt = new DateTime(2026, 1, 17, 8, 0, 0) },
                new User { UserId = 15, Username = "cashier12", PasswordHash = "AQAAAAIAAYagAAAAEPvVVyJsLftU1laW4pCCPFit8lukHRoGMhjbdLJsm1+AHdFG/zXFtY1R2V/IrefaaQ==", FullName = "Phan Nhật Nam", Role = "Cashier", PhoneNumber = "0901000015", IsActive = false, CreatedAt = new DateTime(2026, 1, 17, 8, 30, 0) }
            );

            // 4.2. Bảng Categories (15 bản ghi: giữ nguyên 5 danh mục đầu theo tài liệu giảng viên + 10 danh mục mở rộng)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo." },
                new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà." },
                new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai." },
                new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói." },
                new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật." },
                new Category { CategoryId = 6, CategoryName = "Gạo & Ngũ cốc", Description = "Gạo thơm ST25, yến mạch, đậu các loại." },
                new Category { CategoryId = 7, CategoryName = "Thực phẩm đông lạnh", Description = "Cá viên, xúc xích, há cảo cấp đông." },
                new Category { CategoryId = 8, CategoryName = "Rau củ & Trái cây tươi", Description = "Rau xanh Đà Lạt, trái cây theo mùa." },
                new Category { CategoryId = 9, CategoryName = "Thịt, Cá & Hải sản", Description = "Thịt heo sạch, ức gà, cá hồi phi lê." },
                new Category { CategoryId = 10, CategoryName = "Chăm sóc cá nhân", Description = "Dầu gội, sữa tắm, kem đánh răng." },
                new Category { CategoryId = 11, CategoryName = "Hóa mỹ phẩm & Giặt tẩy", Description = "Nước giặt, nước rửa chén, lau sàn." },
                new Category { CategoryId = 12, CategoryName = "Đồ dùng gia đình", Description = "Khăn giấy, màng bọc thực phẩm, hộp nhựa." },
                new Category { CategoryId = 13, CategoryName = "Cà phê & Ngũ cốc pha uống", Description = "Cà phê hòa tan, ca cao, trà túi lọc." },
                new Category { CategoryId = 14, CategoryName = "Bánh mì & Bánh tươi", Description = "Bánh mì sandwich, bánh bông lan tươi." },
                new Category { CategoryId = 15, CategoryName = "Đồ dùng cho Mẹ & Bé", Description = "Tã giấy, khăn ướt, sữa bột trẻ em." }
            );

            // 4.3. Bảng Products (15 bản ghi: mỗi sản phẩm có Barcode EAN-13 duy nhất, liên kết CategoryId 1..15)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8935001000001", ProductName = "Bánh quy bơ Cosy Marie 288g", Price = 42000m, StockQuantity = 120, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8935001000002", ProductName = "Trà Ô Long Tea+ Plus chai 450ml", Price = 10000m, StockQuantity = 240, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "8935001000003", ProductName = "Sữa tươi tiệt trùng Vinamilk ít đường lốc 4x180ml", Price = 32000m, StockQuantity = 150, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8935001000004", ProductName = "Mì Hảo Hảo tôm chua cay thùng 30 gói", Price = 118000m, StockQuantity = 85, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "8935001000005", ProductName = "Nước mắm Nam Ngư Đệ Nhị chai 900ml", Price = 45000m, StockQuantity = 110, CategoryId = 5 },
                new Product { ProductId = 6, Barcode = "8935001000006", ProductName = "Gạo thơm ST25 Ông Cua túi 5kg", Price = 175000m, StockQuantity = 60, CategoryId = 6 },
                new Product { ProductId = 7, Barcode = "8935001000007", ProductName = "Xúc xích tiệt trùng Vissan gói 500g", Price = 56000m, StockQuantity = 75, CategoryId = 7 },
                new Product { ProductId = 8, Barcode = "8935001000008", ProductName = "Táo Envy New Zealand Family Fresh hộp 1kg", Price = 135000m, StockQuantity = 40, CategoryId = 8 },
                new Product { ProductId = 9, Barcode = "8935001000009", ProductName = "Ức gà phi lê Family Fresh khay 500g", Price = 48000m, StockQuantity = 50, CategoryId = 9 },
                new Product { ProductId = 10, Barcode = "8935001000010", ProductName = "Dầu gội Clear mát lạnh bạc hà 630g", Price = 165000m, StockQuantity = 65, CategoryId = 10 },
                new Product { ProductId = 11, Barcode = "8935001000011", ProductName = "Nước giặt OMO Matic cửa trước túi 3.6kg", Price = 198000m, StockQuantity = 55, CategoryId = 11 },
                new Product { ProductId = 12, Barcode = "8935001000012", ProductName = "Khăn giấy rút Pulppy lốc 3 gói", Price = 54000m, StockQuantity = 130, CategoryId = 12 },
                new Product { ProductId = 13, Barcode = "8935001000013", ProductName = "Cà phê hòa tan G7 3in1 hộp 21 gói", Price = 62000m, StockQuantity = 95, CategoryId = 13 },
                new Product { ProductId = 14, Barcode = "8935001000014", ProductName = "Bánh mì sandwich Family Fresh gói 300g", Price = 22000m, StockQuantity = 45, CategoryId = 14 },
                new Product { ProductId = 15, Barcode = "8935001000015", ProductName = "Khăn ướt em bé Bobby không mùi gói 100 miếng", Price = 35000m, StockQuantity = 90, CategoryId = 15 }
            );

            // 4.4. Bảng Customers (15 bản ghi: SĐT không trùng, địa chỉ cụ thể theo đơn vị hành chính 2 cấp sau NQ 1685/NQ-UBTVQH15, không còn cấp Quận)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "45 Nguyễn Huệ, Phường Sài Gòn, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "128 Võ Văn Tần, Phường Bàn Cờ, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "215 Quang Trung, Phường Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "86 Điện Biên Phủ, Phường Gia Định, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "342 Phan Xích Long, Phường Đức Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" },
                new Customer { CustomerId = 6, CustomerName = "Hoàng Minh Tuấn", PhoneNumber = "0912345606", Address = "102 Võ Văn Ngân, Phường Thủ Đức, TP. HCM", RewardPoints = 210, MembershipRank = "Vàng" },
                new Customer { CustomerId = 7, CustomerName = "Đặng Thu Hà", PhoneNumber = "0912345607", Address = "58 Nguyễn Thị Thập, Phường Tân Hưng, TP. HCM", RewardPoints = 25, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Quang Hải", PhoneNumber = "0912345608", Address = "190 Cộng Hòa, Phường Tân Bình, TP. HCM", RewardPoints = 640, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 9, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0912345609", Address = "74 Sư Vạn Hạnh, Phường Hòa Hưng, TP. HCM", RewardPoints = 95, MembershipRank = "Bạc" },
                new Customer { CustomerId = 10, CustomerName = "Lý Quốc Khánh", PhoneNumber = "0912345610", Address = "312 Nguyễn Trãi, Phường Chợ Lớn, TP. HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 11, CustomerName = "Trương Mỹ Linh", PhoneNumber = "0912345611", Address = "420 Lũy Bán Bích, Phường Phú Thạnh, TP. HCM", RewardPoints = 180, MembershipRank = "Vàng" },
                new Customer { CustomerId = 12, CustomerName = "Đỗ Văn Hùng", PhoneNumber = "0912345612", Address = "165 Trường Chinh, Phường Đông Hưng Thuận, TP. HCM", RewardPoints = 0, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 13, CustomerName = "Phan Thanh Tâm", PhoneNumber = "0912345613", Address = "290 Kinh Dương Vương, Phường An Lạc, TP. HCM", RewardPoints = 75, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Vũ Ngọc Diệp", PhoneNumber = "0912345614", Address = "118 Hoàng Diệu, Phường Xóm Chiếu, TP. HCM", RewardPoints = 550, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 15, CustomerName = "Mai Xuân Trường", PhoneNumber = "0912345615", Address = "54 Lê Văn Việt, Phường Tăng Nhơn Phú, TP. HCM", RewardPoints = 160, MembershipRank = "Vàng" }
            );

            // 4.5. Bảng Orders (15 bản ghi: HD0001..HD0015, có cả khách thành viên và khách vãng lai CustomerId = null, khớp 100% tổng chi tiết)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD0001", CustomerId = 1, UserId = 4, OrderDate = new DateTime(2026, 3, 1, 9, 15, 0), SubTotal = 84000m, DiscountAmount = 4000m, TotalAmount = 80000m, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 2, OrderCode = "HD0002", CustomerId = 2, UserId = 4, OrderDate = new DateTime(2026, 3, 1, 10, 30, 0), SubTotal = 60000m, DiscountAmount = 0m, TotalAmount = 60000m, PaymentMethod = "Chuyển khoản", Status = "Completed" },
                new Order { OrderId = 3, OrderCode = "HD0003", CustomerId = null, UserId = 5, OrderDate = new DateTime(2026, 3, 2, 11, 5, 0), SubTotal = 96000m, DiscountAmount = 0m, TotalAmount = 96000m, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 4, OrderCode = "HD0004", CustomerId = 4, UserId = 5, OrderDate = new DateTime(2026, 3, 2, 14, 20, 0), SubTotal = 118000m, DiscountAmount = 8000m, TotalAmount = 110000m, PaymentMethod = "Thẻ", Status = "Completed" },
                new Order { OrderId = 5, OrderCode = "HD0005", CustomerId = 5, UserId = 6, OrderDate = new DateTime(2026, 3, 3, 16, 45, 0), SubTotal = 90000m, DiscountAmount = 5000m, TotalAmount = 85000m, PaymentMethod = "Ví MoMo", Status = "Completed" },
                new Order { OrderId = 6, OrderCode = "HD0006", CustomerId = 6, UserId = 6, OrderDate = new DateTime(2026, 3, 4, 9, 50, 0), SubTotal = 350000m, DiscountAmount = 15000m, TotalAmount = 335000m, PaymentMethod = "Chuyển khoản", Status = "Completed" },
                new Order { OrderId = 7, OrderCode = "HD0007", CustomerId = null, UserId = 7, OrderDate = new DateTime(2026, 3, 4, 15, 10, 0), SubTotal = 112000m, DiscountAmount = 0m, TotalAmount = 112000m, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 8, OrderCode = "HD0008", CustomerId = 8, UserId = 8, OrderDate = new DateTime(2026, 3, 5, 17, 30, 0), SubTotal = 270000m, DiscountAmount = 20000m, TotalAmount = 250000m, PaymentMethod = "Thẻ", Status = "Completed" },
                new Order { OrderId = 9, OrderCode = "HD0009", CustomerId = 9, UserId = 9, OrderDate = new DateTime(2026, 3, 6, 8, 40, 0), SubTotal = 144000m, DiscountAmount = 4000m, TotalAmount = 140000m, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 10, OrderCode = "HD0010", CustomerId = 11, UserId = 10, OrderDate = new DateTime(2026, 3, 6, 13, 15, 0), SubTotal = 165000m, DiscountAmount = 5000m, TotalAmount = 160000m, PaymentMethod = "Chuyển khoản", Status = "Completed" },
                new Order { OrderId = 11, OrderCode = "HD0011", CustomerId = null, UserId = 11, OrderDate = new DateTime(2026, 3, 7, 10, 0, 0), SubTotal = 198000m, DiscountAmount = 0m, TotalAmount = 198000m, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 12, OrderCode = "HD0012", CustomerId = 13, UserId = 12, OrderDate = new DateTime(2026, 3, 7, 18, 25, 0), SubTotal = 108000m, DiscountAmount = 8000m, TotalAmount = 100000m, PaymentMethod = "Ví MoMo", Status = "Completed" },
                new Order { OrderId = 13, OrderCode = "HD0013", CustomerId = 14, UserId = 13, OrderDate = new DateTime(2026, 3, 8, 9, 35, 0), SubTotal = 186000m, DiscountAmount = 6000m, TotalAmount = 180000m, PaymentMethod = "Thẻ", Status = "Completed" },
                new Order { OrderId = 14, OrderCode = "HD0014", CustomerId = 15, UserId = 14, OrderDate = new DateTime(2026, 3, 8, 15, 50, 0), SubTotal = 88000m, DiscountAmount = 0m, TotalAmount = 88000m, PaymentMethod = "Tiền mặt", Status = "Completed" },
                new Order { OrderId = 15, OrderCode = "HD0015", CustomerId = null, UserId = 1, OrderDate = new DateTime(2026, 3, 9, 19, 10, 0), SubTotal = 70000m, DiscountAmount = 0m, TotalAmount = 70000m, PaymentMethod = "Chuyển khoản", Status = "Completed" }
            );

            // 4.6. Bảng OrderDetails (15 bản ghi: LineTotal = Quantity * UnitPrice - DiscountAmount, khớp chính xác TotalAmount từng Order)
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 42000m, DiscountAmount = 4000m, LineTotal = 80000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 6, UnitPrice = 10000m, DiscountAmount = 0m, LineTotal = 60000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 3, UnitPrice = 32000m, DiscountAmount = 0m, LineTotal = 96000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 1, UnitPrice = 118000m, DiscountAmount = 8000m, LineTotal = 110000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 2, UnitPrice = 45000m, DiscountAmount = 5000m, LineTotal = 85000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 2, UnitPrice = 175000m, DiscountAmount = 15000m, LineTotal = 335000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 2, UnitPrice = 56000m, DiscountAmount = 0m, LineTotal = 112000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 2, UnitPrice = 135000m, DiscountAmount = 20000m, LineTotal = 250000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 3, UnitPrice = 48000m, DiscountAmount = 4000m, LineTotal = 140000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 1, UnitPrice = 165000m, DiscountAmount = 5000m, LineTotal = 160000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 1, UnitPrice = 198000m, DiscountAmount = 0m, LineTotal = 198000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 2, UnitPrice = 54000m, DiscountAmount = 8000m, LineTotal = 100000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 3, UnitPrice = 62000m, DiscountAmount = 6000m, LineTotal = 180000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 4, UnitPrice = 22000m, DiscountAmount = 0m, LineTotal = 88000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 2, UnitPrice = 35000m, DiscountAmount = 0m, LineTotal = 70000m }
            );
        }
    }
}
