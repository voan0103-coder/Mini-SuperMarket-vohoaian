# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)


> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 & Buổi 2 – RESTful Web API (In-Memory), Bảo mật JWT, Phân quyền theo Role & WinForms Client (CRUD)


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


## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết (+ Data Annotations)
│   ├── Controllers/
│   │   ├── AuthController.cs           # API Đăng nhập & cấp phát JWT Token
│   │   ├── CategoriesController.cs     # API CRUD, Tìm kiếm & Phân quyền ([Authorize])
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Phân quyền Xóa (Admin)
│   └── Program.cs                      # Cấu hình JWT Bearer, Authentication/Authorization & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── SessionManager.cs               # Lưu trữ JWT Token, Role, Username & xử lý lỗi HTTP
│   ├── FormLogin.cs                    # Giao diện Đăng nhập hệ thống (admin / cashier)
│   ├── FormMain.cs                     # Giao diện điều hướng chính sau đăng nhập (Danh mục / Khách hàng / Đăng xuất / Thoát)
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD, Search + Bearer Token)
│   └── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD, Search + Phân quyền nút Xóa)
│
└── README.md                           # Tài liệu mô tả dự án
```

---

## 🔐 4. Bảo mật JWT & Phân quyền (Buổi 2)
* **Xác thực Stateless với JWT (`AuthController`):** Endpoint `POST /api/auth/login` kiểm tra tài khoản mẫu và trả về JWT Token (HS256, thời hạn 2 giờ).
* **Tài khoản kiểm thử:**
  * Quản trị viên (`Admin`): `admin` / `123456`
  * Thu ngân (`Cashier`): `cashier` / `123456`
* **Phân quyền Backend (`[Authorize]`):**
  * `CategoriesController`: Yêu cầu đăng nhập hợp lệ (`[Authorize]`), có endpoint riêng `/api/categories/admin-dashboard` (`Admin`) và `/api/categories/staff-pos` (`Admin,Cashier`). Riêng thao tác Xóa danh mục (`DELETE /api/Categories/{id}`) chỉ cho phép `Admin` (`[Authorize(Roles = "Admin")]`).
  * `CustomersController`: Cho phép `Admin,Cashier` Xem/Tìm/Thêm/Sửa; chỉ `Admin` được phép Xóa (`[Authorize(Roles = "Admin")]`).
* **Xác thực dữ liệu (`Data Annotations`):** `Customer.cs` sử dụng `[Required]`, `[StringLength]`, `[RegularExpression]` (SĐT 10 số bắt đầu bằng `0`), `[Range]` (0 – 1.000.000) cho `RewardPoints`.
* **Phía WinForms Client:** Khởi chạy từ `FormLogin` → `FormMain` (điều hướng Quản lý danh mục / Quản lý khách hàng / Đăng xuất / Thoát), lưu Token vào `SessionManager`, tự động đính kèm `Authorization: Bearer <token>` và khóa nút Xóa (`Xóa (Chỉ Admin)`) trên cả `FormCategoryManagement` lẫn `FormCustomerManagement` khi đăng nhập bằng tài khoản `Cashier`.

### Kịch bản kiểm thử HTTP (Swagger / API)
* Chưa đăng nhập gọi `GET /api/Categories` hoặc `GET /api/Customers` → `401 Unauthorized`
* Đăng nhập sai tài khoản/mật khẩu `POST /api/Auth/login` → `401 Unauthorized`
* Đăng nhập đúng (`admin` hoặc `cashier`) → `200 OK` kèm JWT Token
* `Cashier` gọi `GET /api/Categories/staff-pos` → `200 OK`; gọi `GET /api/Categories/admin-dashboard`, `DELETE /api/Categories/{id}` hoặc `DELETE /api/Customers/{id}` → `403 Forbidden`
* `Admin` gọi `GET /api/Categories/admin-dashboard` → `200 OK`; `DELETE /api/Categories/{id}` hoặc `DELETE /api/Customers/{id}` → `204 NoContent`
* Thêm/Sửa khách hàng sai định dạng SĐT hoặc `RewardPoints < 0` → `400 Bad Request`
🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án
Cách chạy đồng thời cả 2 Project trên Visual Studio
Mở tệp .sln bằng Visual Studio.
Nhấp chuột phải vào tên Solution (trên cùng)  chọn Properties.
Chọn mục Startup Project  tích chọn Multiple startup projects.
Thiết lập cột Action cho cả 2 project thành Start:
MiniSupermarket.API  Start
MiniSupermarket.WinForms  Start
Nhấn Apply  OK, sau đó nhấn F5 để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.
Lưu ý: Đảm bảo số cổng (Port) trong BaseAddress (ví dụ: https://localhost:7123/api/) tại FormCategoryManagement.cs và FormCustomerManagement.cs trùng khớp với cổng HTTPS đang chạy của MiniSupermarket.API.
👨‍💻 5. Tác giả
Họ tên sinh viên: [Võ Hoài Ân]
Mã sinh viên: [2124110230]
Lớp học phần: [CCQ2411E]

