using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

#nullable disable

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
public sealed class SupermarketDbContextModelSnapshot : ModelSnapshot
{
    internal static void BuildSnapshot(ModelBuilder modelBuilder) => new SupermarketDbContextModelSnapshot().BuildModel(modelBuilder);

    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.34")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);
        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(item => item.CategoryId).ValueGeneratedOnAdd().UseIdentityColumn();
            entity.Property(item => item.CategoryName).HasMaxLength(100).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(255);
            entity.HasKey(item => item.CategoryId);
            entity.ToTable("Categories");
            entity.HasData(
                new Category { CategoryId = 1, CategoryName = "Rau củ hữu cơ", Description = "Rau xanh, củ quả canh tác hữu cơ" },
                new Category { CategoryId = 2, CategoryName = "Trái cây tươi", Description = "Trái cây theo mùa, nguồn gốc rõ ràng" },
                new Category { CategoryId = 3, CategoryName = "Đạm thực vật", Description = "Đậu hạt, nấm và thực phẩm chay" },
                new Category { CategoryId = 4, CategoryName = "Ngũ cốc và hạt", Description = "Gạo lứt, yến mạch, các loại hạt dinh dưỡng" },
                new Category { CategoryId = 5, CategoryName = "Đồ uống tự nhiên", Description = "Sữa hạt, nước ép và trà thảo mộc" });
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(item => item.CustomerId).ValueGeneratedOnAdd().UseIdentityColumn();
            entity.Property(item => item.CustomerName).HasMaxLength(100).IsRequired().HasColumnType("nvarchar(100)");
            entity.Property(item => item.PhoneNumber).HasMaxLength(15).IsRequired().HasColumnType("varchar(15)");
            entity.Property(item => item.Address).HasMaxLength(200).HasColumnType("nvarchar(200)");
            entity.Property(item => item.RewardPoints).HasDefaultValue(0);
            entity.Property(item => item.MembershipRank).HasMaxLength(50).IsRequired().HasDefaultValue("Chuẩn");
            entity.HasKey(item => item.CustomerId);
            entity.HasIndex(item => item.PhoneNumber).IsUnique();
            entity.ToTable("Customers");
            entity.HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Minh An", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Gia Hân", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Hoàng Phúc", PhoneNumber = "0983344556", Address = "Quận Bình Thạnh, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" });
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(item => item.ProductId).ValueGeneratedOnAdd().UseIdentityColumn();
            entity.Property(item => item.Barcode).HasMaxLength(50).IsRequired();
            entity.Property(item => item.ProductName).HasMaxLength(150).IsRequired();
            entity.Property(item => item.Price).HasColumnType("decimal(18,2)");
            entity.Property(item => item.CostPrice).HasColumnType("decimal(18,2)");
            entity.Property(item => item.StockQuantity).HasDefaultValue(0);
            entity.Property(item => item.MinStockQuantity);
            entity.Property(item => item.BestBeforeDate).HasColumnType("datetime2");
            entity.Property(item => item.CategoryId);
            entity.Property(item => item.Unit).HasMaxLength(20).IsRequired();
            entity.HasKey(item => item.ProductId);
            entity.HasIndex(item => item.Barcode).IsUnique();
            entity.HasIndex(item => item.CategoryId);
            entity.ToTable("Products");
            entity.HasData(
                new Product { ProductId = 1, Barcode = "8938501000011", ProductName = "Cải bó xôi hữu cơ", Price = 32000m, CostPrice = 21000m, StockQuantity = 32, MinStockQuantity = 8, Unit = "bó", CategoryId = 1, BestBeforeDate = new DateTime(2027, 1, 15) },
                new Product { ProductId = 2, Barcode = "8938501000028", ProductName = "Cà rốt Đà Lạt", Price = 28000m, CostPrice = 17000m, StockQuantity = 45, MinStockQuantity = 10, Unit = "kg", CategoryId = 1, BestBeforeDate = new DateTime(2027, 1, 20) },
                new Product { ProductId = 3, Barcode = "8938501000035", ProductName = "Bông cải xanh hữu cơ", Price = 42000m, CostPrice = 29000m, StockQuantity = 18, MinStockQuantity = 6, Unit = "bông", CategoryId = 1, BestBeforeDate = new DateTime(2027, 1, 12) },
                new Product { ProductId = 4, Barcode = "8938501000042", ProductName = "Táo xanh", Price = 68000m, CostPrice = 48000m, StockQuantity = 26, MinStockQuantity = 8, Unit = "kg", CategoryId = 2, BestBeforeDate = new DateTime(2027, 2, 10) },
                new Product { ProductId = 5, Barcode = "8938501000059", ProductName = "Chuối già Nam Mỹ", Price = 36000m, CostPrice = 22000m, StockQuantity = 40, MinStockQuantity = 12, Unit = "kg", CategoryId = 2, BestBeforeDate = new DateTime(2027, 1, 18) },
                new Product { ProductId = 6, Barcode = "8938501000066", ProductName = "Đậu hũ non hữu cơ", Price = 18000m, CostPrice = 11000m, StockQuantity = 20, MinStockQuantity = 5, Unit = "hộp", CategoryId = 3, BestBeforeDate = new DateTime(2027, 1, 10) },
                new Product { ProductId = 7, Barcode = "8938501000073", ProductName = "Nấm đùi gà", Price = 39000m, CostPrice = 25000m, StockQuantity = 14, MinStockQuantity = 5, Unit = "khay", CategoryId = 3, BestBeforeDate = new DateTime(2027, 1, 11) },
                new Product { ProductId = 8, Barcode = "8938501000080", ProductName = "Gạo lứt hữu cơ", Price = 52000m, CostPrice = 36000m, StockQuantity = 55, MinStockQuantity = 10, Unit = "kg", CategoryId = 4 },
                new Product { ProductId = 9, Barcode = "8938501000097", ProductName = "Yến mạch cán dẹt", Price = 74000m, CostPrice = 51000m, StockQuantity = 24, MinStockQuantity = 6, Unit = "túi", CategoryId = 4, BestBeforeDate = new DateTime(2027, 12, 31) },
                new Product { ProductId = 10, Barcode = "8938501000103", ProductName = "Sữa hạt óc chó Nutri", Price = 42000m, CostPrice = 28000m, StockQuantity = 30, MinStockQuantity = 8, Unit = "chai", CategoryId = 5, BestBeforeDate = new DateTime(2027, 4, 30) });
        });

        modelBuilder.Entity<Product>()
            .HasOne(item => item.Category)
            .WithMany(item => item.Products)
            .HasForeignKey(item => item.CategoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
