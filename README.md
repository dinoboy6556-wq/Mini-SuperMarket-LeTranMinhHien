# Nutri Mart – Hệ thống POS và quản lý kho thực phẩm xanh

> **Môn học** Lập trình Ứng dụng .NET Core (229162)
>
> **Bài thực hành** Buổi 5 – ADO.NET và giao dịch dữ liệu
>
> **Họ tên** Lê Trần Minh Hiền
>
> **MSSV** 2124110310

## Kiến trúc

Solution gồm `MiniSupermarket.API` (ASP.NET Core .NET 8, JWT, EF Core, SQL Server) và `MiniSupermarket.WinForms` (.NET 8). Client gọi API bằng `HttpClient` và gửi Bearer token của phiên đăng nhập.

`FormMainShell` có sidebar, thanh tiêu đề và `panelMainContent`. Khi chọn chức năng, shell giải phóng form cũ rồi nhúng form mới với `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`. Menu hiện theo vai trò, nút đang chọn được tô màu. Đăng xuất xóa phiên và quay về màn hình đăng nhập.

## Màn hình và phân quyền

| Màn hình | Admin | Cashier | Warehouse |
|---|:---:|:---:|:---:|
| FormPOS – Bán hàng | Có | Có | |
| FormCategoryManagement – Nhóm hàng | Có | | Có |
| FormProductManagement – Sản phẩm và tồn kho | Có | | Có |
| FormCustomerManagement – Khách hàng | Có | Có | |
| FormOrderHistory – Lịch sử và chi tiết hóa đơn | Có | Có | |
| FormQuickReport – Báo cáo doanh thu | Có | | |
| FormUserManagement – Tài khoản | Có | | |

Admin mở nhóm hàng mặc định, Cashier mở POS, Warehouse mở sản phẩm. Shell kiểm tra quyền khi điều hướng. API kiểm tra vai trò qua JWT ở từng nhóm endpoint. Báo cáo và quản trị tài khoản chỉ dành cho Admin. Khóa tài khoản hoặc đặt lại mật khẩu làm hết hiệu lực token cũ.

POS hỗ trợ tìm mã vạch, chọn số lượng, kiểm tra tiền đưa, lưu hóa đơn và trừ tồn kho trong một giao dịch SQL. Giá được đối chiếu lại ở máy chủ. Có thể xem trước bản in sau khi thanh toán. Báo cáo theo ngày hiển thị số hóa đơn, doanh thu và mặt hàng bán nhiều nhất. Màn hình tài khoản hỗ trợ tạo, đặt lại mật khẩu, khóa và mở khóa.

Admin và Cashier có thể mở Lịch sử đơn hàng, chọn hóa đơn để xem từng sản phẩm, số lượng và thành tiền. Admin được hủy mọi hóa đơn; Cashier chỉ được hủy hóa đơn do tài khoản mình tạo. Hủy hóa đơn hoàn tồn kho và trừ lại đúng số điểm đã cộng trong cùng một giao dịch.

Tiết 2 Buổi 5 bổ sung AdoProductController dùng ADO.NET trực tiếp. Quầy POS gửi mã barcode số bằng Enter để tra cứu nhanh và thêm sản phẩm vào giỏ. API còn có danh sách nạp qua SqlDataAdapter vào DataTable, lọc tồn kho bằng SqlDataReader và thống kê số sản phẩm từng nhóm bằng DataTable.

## Buổi 5 – các tiết còn lại

- **Tiết 3:** `ReportsController` gọi ba stored procedure bằng ADO.NET: doanh thu theo thu ngân, doanh thu theo khoảng ngày và top 5 sản phẩm. Màn hình Báo cáo có tab cho từng báo cáo, chỉ Admin truy cập. Mã SQL độc lập nằm trong `MiniSupermarket.API/Sql/Buoi5StoredProcedures.sql`; migration tạo procedure khi API khởi động.
- **Tiết 4:** `POST /api/inventory-transactions/transfer` chuyển tồn kho giữa hai sản phẩm bằng `SqlTransaction` ở mức `Serializable`. API chỉ commit khi đã trừ kho nguồn và cộng kho đích; nếu thiếu hàng hoặc sản phẩm đích không hợp lệ, nó rollback cả hai thao tác. Chỉ Admin và Warehouse được gọi.
- **Tiết 5:** POS kiểm tra giá, tồn kho và tiền khách đưa rồi ghi hóa đơn, chi tiết, tồn kho và điểm thưởng trong một EF Core transaction. Nếu thao tác gặp lỗi thì toàn bộ giao dịch rollback. Hủy hóa đơn áp dụng cùng nguyên tắc khi hoàn kho và điểm thưởng.

Migration `20261225000100_Buoi5PointsAndReports` thêm số điểm đã cộng và cờ xác định hóa đơn có trừ tồn kho hay không. Hóa đơn mẫu cũ được đánh dấu để thao tác hủy không làm tăng nhầm tồn kho.

### Tự kiểm tra các tiết Buổi 5

1. Đăng nhập Admin, mở từng tab báo cáo và gọi ba endpoint stored procedure. Thử khoảng ngày đảo ngược để xác nhận API trả lỗi dữ liệu đầu vào.
2. Gọi `POST /api/inventory-transactions/transfer` với hai sản phẩm hợp lệ; đọc lại tồn kho để xác nhận nguồn giảm và đích tăng cùng số lượng. Gọi lại với mã sản phẩm đích không tồn tại; tồn kho nguồn phải giữ nguyên vì giao dịch rollback.
3. Đăng nhập Cashier, thanh toán một giỏ có khách hàng. Kiểm tra hóa đơn, tồn kho và điểm khách hàng. Thử gửi tiền thiếu hoặc số lượng vượt tồn; hóa đơn không được tạo và tồn kho không đổi.
4. Mở Lịch sử đơn hàng, hủy hóa đơn vừa tạo rồi kiểm tra tồn kho và điểm được hoàn tác. Cashier khác không được hủy hóa đơn đó; Admin có thể hủy mọi hóa đơn.

## Tài khoản mẫu

Mật khẩu ban đầu của 15 tài khoản là `123456`. Dữ liệu được thêm khi API khởi động lần đầu, mật khẩu lưu dưới dạng hash.

| Vai trò | Tài khoản |
|---|---|
| Admin | `admin01`, `admin02`, `admin_backup`, `supervisor` |
| Cashier | `cashier01`, `cashier02`, `cashier03`, `cashier04`, `cashier05`, `cashier06` |
| Warehouse | `ware01`, `ware02`, `ware03`, `ware04`, `ware05` |

Đây là tài khoản phục vụ bài thực hành. Khi triển khai thực tế cần thay mật khẩu mẫu và khóa JWT qua cấu hình bí mật.

## Dữ liệu mẫu

API bổ sung dữ liệu minh họa khi khởi động, giữ các bản ghi hiện có và tránh thêm trùng theo khóa mẫu. Bộ dữ liệu gồm nhóm hàng, sản phẩm, khách hàng, tài khoản, hóa đơn và chi tiết hóa đơn. Hóa đơn mẫu thuộc tháng 01/2025, dùng để thử báo cáo và không trừ tồn kho hiện tại.

Địa chỉ mẫu được ghi theo số nhà, đường, phường và thành phố, tham khảo [Nghị quyết 1685/NQ-UBTVQH15](https://xaydungchinhsach.chinhphu.vn/toan-van-nghi-quyet-so-1685-nq-ubtvqh15-sap-xep-cac-dvhc-cap-xa-cua-thanh-pho-ho-chi-minh-nam-2025-119250616211341304.htm). Số nhà và địa chỉ khách hàng là ví dụ minh họa. API chỉ thay địa chỉ mẫu cũ khi số điện thoại và địa chỉ cũ còn khớp.

Đặt `DemoData:SeedOnStartup` thành `false` trong cấu hình API để tắt phần bổ sung dữ liệu mẫu. Thao tác này không xóa dữ liệu đã có và không tắt việc tạo tài khoản mẫu.

## Chạy dự án

1. Cài .NET 8 và SQL Server. Khởi động instance `SQLEXPRESS` hoặc sửa `ConnectionStrings:DefaultConnection` trong `MiniSupermarket.API/appsettings.json` theo máy.
2. Mở solution trong Visual Studio, restore NuGet và build. API tự áp dụng migration khi khởi động và thêm tài khoản còn thiếu. Có thể chạy `Update-Database` trong Package Manager Console với project mặc định `MiniSupermarket.API`.
3. Chạy API bằng profile `https` tại `https://localhost:7075`. Chạy `MiniSupermarket.WinForms` và đăng nhập.
4. Thử `admin01`, `cashier01`, `ware01`. Kiểm tra menu, màn hình mặc định, đăng xuất và đăng nhập lại. Dùng Admin để xem báo cáo sau khi thanh toán bằng POS.
5. Trong SSMS, kết nối `.\SQLEXPRESS` bằng Windows Authentication và mở `NutriMartDb`. Các bảng chính gồm `Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`.

## API chính

- `POST /api/auth/login` cấp JWT.
- `/api/categories` và `/api/products` quản lý nhóm hàng và sản phẩm.
- `/api/customers` quản lý khách hàng.
- `GET /api/orders/catalog` và `POST /api/orders/checkout` phục vụ POS.
- `GET /api/orders?page=1&pageSize=50` và `GET /api/orders/{id}` tra cứu hóa đơn cho Admin và Cashier.
- `DELETE /api/orders/{id}` hủy hóa đơn theo quyền của Admin hoặc chủ hóa đơn là Cashier.
- `POST /api/inventory-transactions/transfer` chuyển tồn kho nguyên tử cho Admin và Warehouse; JSON gồm `fromProductId`, `toProductId`, `quantity`.
- `GET /api/ado-products/barcode/{barcode}` tra cứu barcode bằng SqlDataReader.
- `GET /api/ado-products/disconnected-cache` nạp sản phẩm vào DataTable bằng SqlDataAdapter.
- `GET /api/ado-products/filter-stock?minStock=50` tìm mặt hàng cần chú ý tồn kho.
- `GET /api/ado-products/category-counts` đếm số sản phẩm theo nhóm.
- `GET /api/reports/daily?date=yyyy-MM-dd` trả báo cáo cho Admin.
- `GET /api/reports/revenue-by-cashier`, `GET /api/reports/revenue-by-date-range?fromDate=yyyy-MM-dd&toDate=yyyy-MM-dd` và `GET /api/reports/top-products` chạy stored procedure, chỉ Admin truy cập.
- `/api/users` và các action `reset-password`, `toggle-lock` quản lý nhân viên.

Swagger tại `https://localhost:7075/swagger` cho phép thử API sau khi đăng nhập và nhập token ở Authorize.
