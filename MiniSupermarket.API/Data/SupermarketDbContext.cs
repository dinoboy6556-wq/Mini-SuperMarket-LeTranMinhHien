using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public sealed class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options)
    : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<StaffUser> Users => Set<StaffUser>();
    public DbSet<SaleOrder> Orders => Set<SaleOrder>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<StaffUser>().ToTable("Users");
        modelBuilder.Entity<StaffUser>().HasIndex(user => user.Username).IsUnique();
        modelBuilder.Entity<SaleOrder>().ToTable("Orders");
        modelBuilder.Entity<SaleOrder>().Property(order => order.Total).HasPrecision(18, 2);
        modelBuilder.Entity<SaleOrder>().Property(order => order.RewardPointsAwarded).HasDefaultValue(0);
        modelBuilder.Entity<SaleOrder>().Property(order => order.InventoryWasDeducted).HasDefaultValue(true);
        modelBuilder.Entity<SaleOrder>().HasMany(order => order.Details).WithOne(detail => detail.SaleOrder)
            .HasForeignKey(detail => detail.SaleOrderId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<OrderDetail>().ToTable("OrderDetails");
        modelBuilder.Entity<OrderDetail>().Property(detail => detail.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<OrderDetail>().HasOne<Product>().WithMany().HasForeignKey(detail => detail.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<SaleOrder>().HasOne<Customer>().WithMany().HasForeignKey(order => order.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Category>()
            .HasMany(category => category.Products)
            .WithOne(product => product.Category)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .HasIndex(product => product.Barcode)
            .IsUnique();
        modelBuilder.Entity<Customer>()
            .HasIndex(customer => customer.PhoneNumber)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .Property(product => product.StockQuantity)
            .HasDefaultValue(0);
        modelBuilder.Entity<Customer>()
            .Property(customer => customer.RewardPoints)
            .HasDefaultValue(0);
        modelBuilder.Entity<Customer>()
            .Property(customer => customer.MembershipRank)
            .HasDefaultValue("Chuẩn");

        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Rau củ hữu cơ", Description = "Rau xanh, củ quả canh tác hữu cơ" },
            new Category { CategoryId = 2, CategoryName = "Trái cây tươi", Description = "Trái cây theo mùa, nguồn gốc rõ ràng" },
            new Category { CategoryId = 3, CategoryName = "Đạm thực vật", Description = "Đậu hạt, nấm và thực phẩm chay" },
            new Category { CategoryId = 4, CategoryName = "Ngũ cốc và hạt", Description = "Gạo lứt, yến mạch, các loại hạt dinh dưỡng" },
            new Category { CategoryId = 5, CategoryName = "Đồ uống tự nhiên", Description = "Sữa hạt, nước ép và trà thảo mộc" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Barcode = "8938501000011", ProductName = "Cải bó xôi hữu cơ", Price = 32000m, CostPrice = 21000m, StockQuantity = 32, MinStockQuantity = 8, Unit = "bó", CategoryId = 1, BestBeforeDate = new DateTime(2027, 1, 15) },
            new Product { ProductId = 2, Barcode = "8938501000028", ProductName = "Cà rốt Đà Lạt", Price = 28000m, CostPrice = 17000m, StockQuantity = 45, MinStockQuantity = 10, Unit = "kg", CategoryId = 1, BestBeforeDate = new DateTime(2027, 1, 20) },
            new Product { ProductId = 3, Barcode = "8938501000035", ProductName = "Bông cải xanh hữu cơ", Price = 42000m, CostPrice = 29000m, StockQuantity = 18, MinStockQuantity = 6, Unit = "bông", CategoryId = 1, BestBeforeDate = new DateTime(2027, 1, 12) },
            new Product { ProductId = 4, Barcode = "8938501000042", ProductName = "Táo xanh", Price = 68000m, CostPrice = 48000m, StockQuantity = 26, MinStockQuantity = 8, Unit = "kg", CategoryId = 2, BestBeforeDate = new DateTime(2027, 2, 10) },
            new Product { ProductId = 5, Barcode = "8938501000059", ProductName = "Chuối già Nam Mỹ", Price = 36000m, CostPrice = 22000m, StockQuantity = 40, MinStockQuantity = 12, Unit = "kg", CategoryId = 2, BestBeforeDate = new DateTime(2027, 1, 18) },
            new Product { ProductId = 6, Barcode = "8938501000066", ProductName = "Đậu hũ non hữu cơ", Price = 18000m, CostPrice = 11000m, StockQuantity = 20, MinStockQuantity = 5, Unit = "hộp", CategoryId = 3, BestBeforeDate = new DateTime(2027, 1, 10) },
            new Product { ProductId = 7, Barcode = "8938501000073", ProductName = "Nấm đùi gà", Price = 39000m, CostPrice = 25000m, StockQuantity = 14, MinStockQuantity = 5, Unit = "khay", CategoryId = 3, BestBeforeDate = new DateTime(2027, 1, 11) },
            new Product { ProductId = 8, Barcode = "8938501000080", ProductName = "Gạo lứt hữu cơ", Price = 52000m, CostPrice = 36000m, StockQuantity = 55, MinStockQuantity = 10, Unit = "kg", CategoryId = 4 },
            new Product { ProductId = 9, Barcode = "8938501000097", ProductName = "Yến mạch cán dẹt", Price = 74000m, CostPrice = 51000m, StockQuantity = 24, MinStockQuantity = 6, Unit = "túi", CategoryId = 4, BestBeforeDate = new DateTime(2027, 12, 31) },
            new Product { ProductId = 10, Barcode = "8938501000103", ProductName = "Sữa hạt óc chó Nutri", Price = 42000m, CostPrice = 28000m, StockQuantity = 30, MinStockQuantity = 8, Unit = "chai", CategoryId = 5, BestBeforeDate = new DateTime(2027, 4, 30) }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Minh An", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Gia Hân", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Hoàng Phúc", PhoneNumber = "0983344556", Address = "Quận Bình Thạnh, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" }
        );
    }
}
