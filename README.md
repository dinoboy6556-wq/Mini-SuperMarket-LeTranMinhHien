# 🥬 NUTRI MART - HỆ THỐNG POS VÀ QUẢN LÝ KHO THỰC PHẨM XANH


> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 3 – SQL Server, EF Core Code-First và quản lý kho Nutri Mart
> **Họ tên:** Lê Trần Minh Hiền  
> **MSSV:** 2124110310

---


## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.


---


## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, SQL Server, EF Core Code-First, async LINQ và JWT
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026


---


## 🔐 3. Bảo mật và phân quyền (Buổi 2)

* API cấp JWT tại `POST /api/auth/login`; tài khoản mẫu là `admin` hoặc `cashier`, mật khẩu `123456`.
* API nhóm hàng và khách hàng yêu cầu Bearer token. Admin và Cashier có thể thao tác khách hàng; chỉ Admin được xóa.
* Dữ liệu khách hàng được kiểm tra bằng Data Annotations trước khi xử lý.
* WinForms mở màn hình đăng nhập trước, sau đó hiển thị trang chính để chọn quản lý nhóm hàng hoặc khách hàng. Token được lưu trong `SessionManager` và gửi khi gọi API. Với vai trò Cashier, nút xóa khách hàng bị khóa.
* Swagger có nút Authorize để kiểm thử các trường hợp chưa đăng nhập, sai quyền và dữ liệu không hợp lệ.

## 🥬 SQL Server và tồn kho Nutri Mart (Buổi 3)

* API dùng EF Core Code-First với SQL Server; danh mục, sản phẩm và khách hàng được lưu bền vững trong database `NutriMartDb`.
* Sản phẩm có mã vạch, đơn vị tính, giá bán, giá vốn, số lượng tồn, mức tồn tối thiểu và hạn sử dụng.
* API sản phẩm hỗ trợ tìm theo tên/mã vạch, xem mặt hàng sắp hết và CRUD có phân quyền Admin.
* Migration đầu tiên tạo ba bảng `Categories`, `Products`, `Customers` và nạp dữ liệu mẫu thực phẩm xanh.
* Chuỗi kết nối hiện dùng SQL Server `.\SQLEXPRESS`; đổi `ConnectionStrings:DefaultConnection` nếu máy dùng instance khác.
* Trong Visual Studio Package Manager Console, chọn project mặc định `MiniSupermarket.API` rồi chạy `Update-Database`. Cần khởi động SQL Server và restore NuGet packages trước.
* Phạm vi Buổi 3 tập trung vào danh mục, sản phẩm, tồn kho và khách hàng; nghiệp vụ lập hóa đơn/giỏ hàng POS chưa nằm trong phần hiện thực này.

## 4. Chạy và đối soát Buổi 3

1. Mở solution trong Visual Studio và khôi phục NuGet packages. Khởi động SQL Server đang dùng.
2. Trong `MiniSupermarket.API/appsettings.json`, đặt `DefaultConnection` theo tên instance SQL Server của máy. Ví dụ với SQL Express, dùng `Server=.\SQLEXPRESS;Database=NutriMartDb;Trusted_Connection=True;TrustServerCertificate=True;`.
3. Mở Package Manager Console, chọn `MiniSupermarket.API` làm Default project và chạy `Update-Database`. Migration `InitialNutriMart` đã có trong project.
4. Chạy API bằng profile `https` để Swagger mở tại `https://localhost:7075/swagger`. Gọi `POST /api/auth/login` với tài khoản `admin` và mật khẩu `123456`, sau đó dùng token trả về trong nút Authorize.
5. Trong Swagger, gọi `GET /api/categories` và `GET /api/customers`. Thử thêm một nhóm hàng hoặc khách hàng, sau đó gọi lại GET để đối chiếu.
6. Chạy WinForms khi API đang mở. Đăng nhập, chọn nhóm hàng hoặc khách hàng, thử thêm, sửa, tìm kiếm và xóa một bản ghi thử. Tắt rồi mở lại API và WinForms để kiểm tra dữ liệu vẫn còn.
7. Trong SSMS, kết nối cùng instance và mở `NutriMartDb`. Có thể đối soát bằng các truy vấn dưới đây.

```sql
SELECT * FROM dbo.Categories;
SELECT * FROM dbo.Products;
SELECT * FROM dbo.Customers;
SELECT * FROM dbo.__EFMigrationsHistory;
```

---

## 📂 5. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
NutriMart/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   ├── Product.cs                  # Mã vạch, giá bán, giá vốn và tồn kho
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết
│   ├── Data/
│   │   └── SupermarketDbContext.cs     # DbContext, quan hệ và dữ liệu Nutri Mart
│   ├── Migrations/                     # Migration khởi tạo NutriMartDb
│   ├── Controllers/
│   │   ├── AuthController.cs           # Đăng nhập và cấp JWT
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng
│   │   ├── ProductsController.cs       # API sản phẩm và tồn kho thấp
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT
│   └── Program.cs                      # Cấu hình dịch vụ & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormLogin.cs                    # Đăng nhập và mở màn hình quản lý
│   ├── FormDashboard.cs                # Trang chọn phân hệ nhóm hàng hoặc khách hàng
│   ├── SessionManager.cs               # Lưu JWT, vai trò và hỗ trợ gọi API có token
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   └── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search)
│
└── README.md                           # Tài liệu mô tả dự án
