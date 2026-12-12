# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)


> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)  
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
* **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ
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

---

## 📂 4. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết
│   ├── Controllers/
│   │   ├── AuthController.cs           # Đăng nhập và cấp JWT
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng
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
