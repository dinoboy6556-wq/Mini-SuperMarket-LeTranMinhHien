using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using MiniSupermarket.API.Data;

#nullable disable

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261212000100_InitialNutriMart")]
public partial class InitialNutriMart : Migration
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
        => SupermarketDbContextModelSnapshot.BuildSnapshot(modelBuilder);

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                CategoryId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Categories", row => row.CategoryId));

        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                CustomerId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn")
            },
            constraints: table => table.PrimaryKey("PK_Customers", row => row.CustomerId));

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                ProductId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                StockQuantity = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                MinStockQuantity = table.Column<int>(type: "int", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                BestBeforeDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                CategoryId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", row => row.ProductId);
                table.ForeignKey(
                    name: "FK_Products_Categories_CategoryId",
                    column: row => row.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "CategoryId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "CategoryId", "CategoryName", "Description" },
            values: new object[,]
            {
                { 1, "Rau củ hữu cơ", "Rau xanh, củ quả canh tác hữu cơ" },
                { 2, "Trái cây tươi", "Trái cây theo mùa, nguồn gốc rõ ràng" },
                { 3, "Đạm thực vật", "Đậu hạt, nấm và thực phẩm chay" },
                { 4, "Ngũ cốc và hạt", "Gạo lứt, yến mạch, các loại hạt dinh dưỡng" },
                { 5, "Đồ uống tự nhiên", "Sữa hạt, nước ép và trà thảo mộc" }
            });

        migrationBuilder.InsertData(
            table: "Customers",
            columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
            values: new object[,]
            {
                { 1, "Quận 1, TP. HCM", "Nguyễn Minh An", "Vàng", "0901122334", 150 },
                { 2, "Quận 3, TP. HCM", "Trần Gia Hân", "Bạc", "0918877665", 50 },
                { 3, "Quận Bình Thạnh, TP. HCM", "Lê Hoàng Phúc", "Chuẩn", "0983344556", 10 }
            });

        migrationBuilder.InsertData(
            table: "Products",
            columns: new[] { "ProductId", "Barcode", "BestBeforeDate", "CategoryId", "CostPrice", "MinStockQuantity", "Price", "ProductName", "StockQuantity", "Unit" },
            values: new object[,]
            {
                { 1, "8938501000011", new DateTime(2027, 1, 15), 1, 21000m, 8, 32000m, "Cải bó xôi hữu cơ", 32, "bó" },
                { 2, "8938501000028", new DateTime(2027, 1, 20), 1, 17000m, 10, 28000m, "Cà rốt Đà Lạt", 45, "kg" },
                { 3, "8938501000035", new DateTime(2027, 1, 12), 1, 29000m, 6, 42000m, "Bông cải xanh hữu cơ", 18, "bông" },
                { 4, "8938501000042", new DateTime(2027, 2, 10), 2, 48000m, 8, 68000m, "Táo xanh", 26, "kg" },
                { 5, "8938501000059", new DateTime(2027, 1, 18), 2, 22000m, 12, 36000m, "Chuối già Nam Mỹ", 40, "kg" },
                { 6, "8938501000066", new DateTime(2027, 1, 10), 3, 11000m, 5, 18000m, "Đậu hũ non hữu cơ", 20, "hộp" },
                { 7, "8938501000073", new DateTime(2027, 1, 11), 3, 25000m, 5, 39000m, "Nấm đùi gà", 14, "khay" },
                { 8, "8938501000080", null, 4, 36000m, 10, 52000m, "Gạo lứt hữu cơ", 55, "kg" },
                { 9, "8938501000097", new DateTime(2027, 12, 31), 4, 51000m, 6, 74000m, "Yến mạch cán dẹt", 24, "túi" },
                { 10, "8938501000103", new DateTime(2027, 4, 30), 5, 28000m, 8, 42000m, "Sữa hạt óc chó Nutri", 30, "chai" }
            });

        migrationBuilder.CreateIndex("IX_Customers_PhoneNumber", "Customers", "PhoneNumber", unique: true);
        migrationBuilder.CreateIndex("IX_Products_Barcode", "Products", "Barcode", unique: true);
        migrationBuilder.CreateIndex("IX_Products_CategoryId", "Products", "CategoryId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Customers");
        migrationBuilder.DropTable(name: "Products");
        migrationBuilder.DropTable(name: "Categories");
    }
}
