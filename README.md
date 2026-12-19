# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI – FAMILY FRESH (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: `229162`)  
> **Sinh viên thực hiện:** Võ Hoài Ân – **MSSV:** `2124110230` – **Lớp:** `CCQ2411E`  
> **Đồ án:** Xây dựng Ứng dụng Quản lý Cửa hàng Tiện lợi với ASP.NET Core và Windows Forms – **Siêu thị Mini Family Fresh**  
> **Nhánh hiện tại:** `buoi-3` (Tích hợp CSDL MariaDB với Entity Framework Core, nghiệp vụ Sản phẩm, Đơn hàng / POS & WinForms Client)

---

## 1. Mục tiêu Đồ án

Xây dựng hệ thống quản lý bán lẻ cho cửa hàng tiện lợi / **Siêu thị Mini Family Fresh** theo mô hình Client – Server hoàn chỉnh, gồm:
- Quản lý danh mục hàng hóa (`Categories`) và sản phẩm tồn kho theo mã vạch (`Products`).
- Quản lý khách hàng thân thiết (`Customers`) và điểm tích lũy.
- Bán hàng tại quầy POS (`FormPos`), lập hóa đơn giao dịch nguyên tử (transaction chống âm kho), tra cứu và hủy hóa đơn có hoàn kho (`Orders`, `OrderDetails`).
- Xác thực người dùng bằng JWT Bearer và phân quyền theo vai trò (`Admin`, `Cashier`).

---

## 2. Công nghệ Sử dụng & Kiến trúc Hệ thống

Luồng xử lý tổng thể:

```text
Windows Forms (.NET 8)
        │  HttpClient + System.Net.Http.Json (JWT Bearer)
        ▼
ASP.NET Core Web API (.NET 8)
        │  Entity Framework Core 8 (Code First + Migrations)
        │  Pomelo.EntityFrameworkCore.MySql 8.0.3 | EF Core Tools/Design 8.0.11
        ▼
MariaDB 10.4.32 (XAMPP)
```

| Tầng | Công nghệ / Gói chính |
| :--- | :--- |
| **Frontend (Desktop Client)** | Windows Forms (`.NET 8.0`), `HttpClient`, `System.Net.Http.Json` |
| **Backend (Web API)** | ASP.NET Core Web API (`.NET 8.0`), JWT Bearer (`8.0.11`), `System.IdentityModel.Tokens.Jwt 8.2.1`, Swagger UI (`Swashbuckle.AspNetCore 6.6.2`) |
| **ORM & Migration** | Entity Framework Core `8.0.11` (`Design`, `Tools`), `Pomelo.EntityFrameworkCore.MySql 8.0.3` |
| **Hệ quản trị CSDL** | MariaDB `10.4.32` (cài kèm XAMPP) |
| **Telemetry / Aspire Host** | `Mini-SuperMarket-vohoaian.ServiceDefaults` (`OpenTelemetry.Exporter.OpenTelemetryProtocol 1.15.3`), `Mini-SuperMarket-vohoaian.AppHost` (Aspire `9.2.1`) |
| **Công cụ phát triển** | Visual Studio 2022 / 2026 |

---

## 3. Lưu ý Khác biệt CSDL so với Bài giảng Gốc

| Tiêu chí | Tài liệu giảng viên (gốc) | Dự án thực tế (`Mini-SuperMarket-vohoaian`) |
| :--- | :--- | :--- |
| **Hệ quản trị CSDL** | SQL Server | **MariaDB / MySQL (XAMPP – `10.4.32`)** |
| **EF Core Provider** | `Microsoft.EntityFrameworkCore.SqlServer` | **`Pomelo.EntityFrameworkCore.MySql 8.0.3`** |
| **Cấu hình ServerVersion** | Không cần | **`new MariaDbServerVersion(new Version(10, 4, 32))`** |
| **Môi trường chạy DB** | SQL Server / LocalDB | XAMPP Control Panel (service MySQL/MariaDB, port mặc định `3306`) |

---

## 4. Cấu trúc Solution Thực tế

> **Lưu ý quan trọng:** Project Backend API chính nằm trong Solution là **`Mini-SuperMarket-vohoaian/MiniSupermarket.API.csproj`**. Thư mục `MiniSupermarket.API/` (nếu tồn tại ở root) là thư mục template phụ nằm **ngoài** file `Mini-SuperMarket-vohoaian.sln` và không được build/chạy cùng Solution.

```text
Mini-SuperMarket-vohoaian/
├── Mini-SuperMarket-vohoaian.sln                 # File Solution chính
│
├── Mini-SuperMarket-vohoaian/                    # ★ Project API chính (MiniSupermarket.API.csproj)
│   ├── Controllers/
│   │   ├── AuthController.cs                     # Đăng nhập & cấp JWT Token
│   │   ├── CategoriesController.cs               # CRUD, Tìm kiếm, Phân quyền danh mục
│   │   ├── CustomersController.cs                # CRUD, Tìm kiếm, Phân quyền khách hàng
│   │   ├── ProductsController.cs                 # CRUD, Tìm kiếm, Lọc theo danh mục
│   │   └── OrdersController.cs                   # POS checkout (transaction), tra cứu & hủy đơn hoàn kho
│   ├── Models/                                   # 6 Entity nghiệp vụ: User, Category, Product, Customer, Order, OrderDetail
│   ├── Migrations/
│   │   ├── 20261212081719_InitialCreateDatabase.cs
│   │   └── 20261212083414_AddRemainingFourTablesAndSeedData.cs
│   ├── Properties/launchSettings.json            # HTTPS: https://localhost:7246 | HTTP: http://localhost:5082
│   └── Program.cs                                # DI DbContext (Pomelo MariaDB), JWT Bearer, Swagger
│
├── MiniSupermarket.WinForms/                     # Project Desktop Client (.NET 8 Windows Forms)
│   ├── Program.cs                                # Entry point (khởi chạy từ FormLogin)
│   ├── SessionManager.cs                         # Lưu JWT Token, Role, User info & helper HTTP
│   ├── FormLogin.cs                              # Màn hình đăng nhập
│   ├── FormMain.cs                               # Menu điều hướng chính
│   ├── FormCategoryManagement.cs                 # Quản lý Nhóm hàng
│   ├── FormCustomerManagement.cs                 # Quản lý Khách hàng
│   ├── FormProductManagement.cs                  # Quản lý Sản phẩm
│   ├── FormPos.cs                                # Màn hình Bán hàng tại quầy (POS)
│   └── FormOrderManagement.cs                    # Quản lý & Hủy hóa đơn
│
├── Mini-SuperMarket-vohoaian.ServiceDefaults/    # Cấu hình OpenTelemetry / Health checks dùng chung
├── Mini-SuperMarket-vohoaian.AppHost/            # .NET Aspire AppHost (Aspire 9.2.1)
└── README.md                                     # Tài liệu dự án
```

---

## 5. Sơ đồ Thực thể Liên kết (ERD)

Hệ thống gồm **6 bảng nghiệp vụ** được tạo bằng EF Core Code First với:
- **5 khóa ngoại (Foreign Key)** đều cấu hình `ON DELETE RESTRICT` để bảo vệ toàn vẹn lịch sử dữ liệu.
- **4 Unique Index:** `Users.Username`, `Products.Barcode`, `Customers.PhoneNumber`, `Orders.OrderCode`.
- **Dữ liệu mẫu (Seed Data):** **15 bản ghi / bảng × 6 bảng = 90 bản ghi mẫu**.

```mermaid
erDiagram
    Users ||--o{ Orders : "UserId (ON DELETE RESTRICT)"
    Customers ||--o{ Orders : "CustomerId nullable (ON DELETE RESTRICT)"
    Categories ||--o{ Products : "CategoryId (ON DELETE RESTRICT)"
    Orders ||--o{ OrderDetails : "OrderId (ON DELETE RESTRICT)"
    Products ||--o{ OrderDetails : "ProductId (ON DELETE RESTRICT)"

    Users {
        int UserId PK
        varchar(50) Username UK
        varchar(255) PasswordHash
        varchar(100) FullName
        varchar(20) Role
        varchar(15) PhoneNumber
        bool IsActive
        datetime CreatedAt
    }

    Categories {
        int CategoryId PK
        varchar(100) CategoryName
        varchar(255) Description
    }

    Products {
        int ProductId PK
        varchar(50) Barcode UK
        varchar(150) ProductName
        decimal(18_2) Price
        int StockQuantity
        int CategoryId FK
    }

    Customers {
        int CustomerId PK
        varchar(100) CustomerName
        varchar(15) PhoneNumber UK
        varchar(200) Address
        int RewardPoints
        varchar(50) MembershipRank
    }

    Orders {
        int OrderId PK
        varchar(30) OrderCode UK
        int CustomerId FK "nullable"
        int UserId FK
        datetime OrderDate
        decimal(18_2) SubTotal
        decimal(18_2) DiscountAmount
        decimal(18_2) TotalAmount
        varchar(30) PaymentMethod
        varchar(30) Status
    }

    OrderDetails {
        int OrderDetailId PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal(18_2) UnitPrice
        decimal(18_2) DiscountAmount
        decimal(18_2) LineTotal
    }
```

---

## 6. Danh sách API Endpoint Thực tế & Phân quyền

Tất cả endpoint (trừ `POST /api/auth/login`) đều yêu cầu header `Authorization: Bearer <JWT_Token>`.

### 6.1. `AuthController` (`/api/auth`)
| HTTP Method | Route | Quyền truy cập | Mô tả |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Công khai | Xác thực `Username` / `Password`, trả về JWT Token & thông tin user |

### 6.2. `CategoriesController` (`/api/categories`) – Mặc định `[Authorize]`
| HTTP Method | Route | Quyền truy cập | Mô tả |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/categories` | `Authorize` (đã đăng nhập) | Lấy danh sách nhóm hàng |
| `GET` | `/api/categories/{id}` | `Authorize` | Lấy chi tiết nhóm hàng theo ID |
| `GET` | `/api/categories/search` | `Authorize` | Tìm kiếm nhóm hàng theo từ khóa |
| `POST` | `/api/categories` | `Authorize` | Thêm nhóm hàng mới |
| `PUT` | `/api/categories/{id}` | `Authorize` | Cập nhật nhóm hàng |
| `DELETE` | `/api/categories/{id}` | **`Admin`** | Xóa nhóm hàng |
| `GET` | `/api/categories/admin-dashboard` | **`Admin`** | Endpoint kiểm tra quyền quản trị |
| `GET` | `/api/categories/staff-pos` | `Admin,Cashier` | Endpoint kiểm tra quyền nhân viên POS |

### 6.3. `CustomersController` (`/api/customers`) – Mặc định `[Authorize(Roles = "Admin,Cashier")]`
| HTTP Method | Route | Quyền truy cập | Mô tả |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/customers` | `Admin,Cashier` | Lấy danh sách khách hàng |
| `GET` | `/api/customers/{id}` | `Admin,Cashier` | Lấy chi tiết khách hàng |
| `GET` | `/api/customers/search` | `Admin,Cashier` | Tìm kiếm khách hàng |
| `POST` | `/api/customers` | `Admin,Cashier` | Thêm khách hàng mới (validate SĐT, Unique Index) |
| `PUT` | `/api/customers/{id}` | `Admin,Cashier` | Cập nhật khách hàng |
| `DELETE` | `/api/customers/{id}` | **`Admin`** | Xóa khách hàng |

### 6.4. `ProductsController` (`/api/products`) – Mặc định `[Authorize(Roles = "Admin,Cashier")]`
| HTTP Method | Route | Quyền truy cập | Mô tả |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/products` | `Admin,Cashier` | Lấy danh sách sản phẩm |
| `GET` | `/api/products/{id}` | `Admin,Cashier` | Lấy chi tiết sản phẩm |
| `GET` | `/api/products/search` | `Admin,Cashier` | Tìm kiếm sản phẩm |
| `GET` | `/api/products/category/{categoryId}` | `Admin,Cashier` | Lọc sản phẩm theo danh mục |
| `POST` | `/api/products` | `Admin,Cashier` | Thêm sản phẩm mới (Unique `Barcode`) |
| `PUT` | `/api/products/{id}` | `Admin,Cashier` | Cập nhật thông tin / tồn kho sản phẩm |
| `DELETE` | `/api/products/{id}` | **`Admin`** | Xóa sản phẩm |

### 6.5. `OrdersController` (`/api/orders`) – Mặc định `[Authorize(Roles = "Admin,Cashier")]`
| HTTP Method | Route | Quyền truy cập | Mô tả |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/orders` | `Admin,Cashier` | Lấy danh sách hóa đơn |
| `GET` | `/api/orders/{id}` | `Admin,Cashier` | Lấy chi tiết hóa đơn |
| `GET` | `/api/orders/{id}/details` | `Admin,Cashier` | Lấy danh sách dòng chi tiết mặt hàng của hóa đơn |
| `GET` | `/api/orders/search` | `Admin,Cashier` | Tìm kiếm hóa đơn |
| `POST` | `/api/orders` | `Admin,Cashier` | Lập hóa đơn POS (transaction nguyên tử, chống âm kho, anti-spoofing giá/tổng tiền) |
| `PUT` | `/api/orders/{id}/cancel` | **`Admin`** | Hủy hóa đơn và hoàn lại tồn kho |

---

## 7. Hướng dẫn Cài đặt, Migration & Chạy Dự án

### Bước 1: Khởi động XAMPP (MariaDB)
1. Mở **XAMPP Control Panel**.
2. Nhấn **Start** cho **MySQL** (MariaDB `10.4.32`, cổng mặc định `3306`).
3. Kiểm tra cấu hình chuỗi kết nối (`ConnectionStrings`) và khóa JWT trong file cấu hình nội bộ của project `Mini-SuperMarket-vohoaian/` (sử dụng User Secrets hoặc `appsettings.Development.json` khi triển khai; **không commit mật khẩu production hoặc JWT Secret lên Git**).

### Bước 2: Chạy EF Core Migrations
Mở **Package Manager Console** trong Visual Studio (Default project: `MiniSupermarket.API`) hoặc terminal tại thư mục `Mini-SuperMarket-vohoaian/`:

```powershell
# Áp dụng 2 migration có sẵn (InitialCreateDatabase & AddRemainingFourTablesAndSeedData)
dotnet ef database update
```

Sau khi chạy xong, CSDL sẽ có đầy đủ 6 bảng, 5 FK `ON DELETE RESTRICT`, 4 Unique Index và 90 bản ghi dữ liệu mẫu (15 bản ghi/bảng).

### Bước 3: Chạy Backend API & WinForms bằng Visual Studio
1. Mở file `Mini-SuperMarket-vohoaian.sln` bằng Visual Studio 2022/2026.
2. Nhấp chuột phải vào **Solution** → **Properties** → **Startup Project** → chọn **Multiple startup projects**:
   - `MiniSupermarket.API` → **Start**
   - `MiniSupermarket.WinForms` → **Start**
3. Nhấn **Apply** → **OK**, sau đó nhấn **F5**.
4. Backend khởi chạy với profile `https`:
   - API Base URL: `https://localhost:7246` (HTTP phụ: `http://localhost:5082`)
   - Swagger UI: `https://localhost:7246/swagger`

---

## 8. Tài khoản Kiểm thử (Môi trường Học tập / Dev)

> **Cảnh báo bảo mật:** Các tài khoản dưới đây chỉ dùng cho môi trường **học tập / phát triển cục bộ (dev)**. Mật khẩu lưu trong bảng `Users` được băm bằng **`PBKDF2-HMAC-SHA512`** (chuẩn ASP.NET Core Identity V3), không lưu plain-text. Không đưa JWT Secret hay mật khẩu production vào tài liệu hoặc mã nguồn.

| Vai trò (`Role`) | Tên đăng nhập (`Username`) | Mật khẩu (Dev) |
| :--- | :--- | :--- |
| `Admin` | `admin` | `123456` |
| `Cashier` | `cashier` | `123456` |

---

## 9. Kết quả Kiểm thử Thực tế & Trạng thái Hiện tại

| Hạng mục | Phạm vi / Môi trường | Kết quả | Ghi chú |
| :--- | :--- | :--- | :--- |
| **Build API & WinForms (Lab 4)** | `MiniSupermarket.API` & `MiniSupermarket.WinForms` | **0 Error** | API build `0 Error, 0 Warning`; WinForms build `0 Error` (10 warning `CS8669` trong `*.Designer.cs`). Đã nâng `OpenTelemetry.Exporter.OpenTelemetryProtocol` lên `1.15.3` vá `NU1902`. |
| **Backend Core QA (Buổi 3)** | DB test `minisupermarketdb_test` | **59 / 59 PASS** | Kiểm thử Auth, Categories, Customers, Products, validation & phân quyền. |
| **Orders & POS QA (Buổi 3)** | DB tạm `minisupermarketdb_test_orders` | **26 / 26 PASS** | Bao gồm transaction rollback, 2 request đồng thời chống âm kho, anti-spoofing giá/thành tiền, hủy đơn hoàn kho. |
| **Lab 4 API & RBAC 3 vai trò QA** | DB tạm `minisupermarketdb_lab4_test` | **31 / 31 PASS** | Kiểm thử `UsersController` (tạo `ware01` Warehouse, reset pass, khóa/mở khóa, chặn khóa Admin cuối `409`), `GET /api/products/barcode/{barcode}`, `GET /api/orders/quick-report`, phân quyền `Admin` / `Cashier` / `Warehouse` & hồi quy POS. |
| **WinForms JSON Contract** | Đối chiếu DTO / JSON API với WinForms | **Khớp 100%** | Schema request/response tương thích hoàn toàn với Backend. |
| **WinForms GUI thực tế** | Kiểm thử tương tác thủ công trên Visual Studio | **`NOT TESTED (GUI)`** | Môi trường agent không thao tác trực tiếp Windows GUI; xem checklist tự kiểm tra nhanh bên dưới. |

---

## 9.1. Kiến trúc Lab 4 – Single-Form Shell (`FormMainShell`) & Phân quyền 3 vai trò

### Cấu trúc `FormMainShell` (1280 × 720, Resizable)
- **`panelSidebar`** (`Dock = Left`, `Width = 230`, nền `RGB(24, 30, 48)`): Logo **FAMILY FRESH**, 6 nút điều hướng (`btnPOS`, `btnCategory`, `btnProduct`, `btnCustomer`, `btnReports`, `btnUserManage`) đổi màu active `RGB(41, 100, 180)` + nút `btnLogout` ở footer.
- **`panelTopHeader`** (`Dock = Top`, `Height = 60`, nền trắng): `lblTitle` (tên màn hình hiện tại) & `lblUserInfo` (tài khoản và vai trò).
- **`panelMainContent`** (`Dock = Fill`, nền `RGB(244, 245, 247)`): Nhúng động Form con (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`), không mở cửa sổ rời rạc bằng `ShowDialog()`.

### Bảng phân quyền RBAC 3 vai trò (2 lớp: Sidebar + Action + Backend `[Authorize]`)

| Chức năng / Form con | Endpoint API chính | Admin | Cashier | Warehouse |
| :--- | :--- | :---: | :---: | :---: |
| **Bán hàng POS (`FormPos`)** *(Barcode Enter, Tiền thừa, F9)* | `GET /api/products/barcode/{barcode}`, `POST /api/orders` | Có | Có *(Mặc định)* | Không |
| **Quản lý nhóm hàng (`FormCategoryManagement`)** | `/api/categories` (`POST/PUT`: Admin, Warehouse; `DELETE`: Admin) | Có *(Mặc định)* | Không | Có |
| **Quản lý sản phẩm (`FormProductManagement`)** | `/api/products` (`POST/PUT`: Admin, Warehouse; `DELETE`: Admin) | Có | Không | Có *(Mặc định)* |
| **Quản lý khách hàng (`FormCustomerManagement`)** | `/api/customers` (`GET/POST/PUT`: Admin, Cashier; `DELETE`: Admin) | Có | Có | Không |
| **Báo cáo nhanh (`FormQuickReport`)** | `GET /api/orders/quick-report?date=yyyy-MM-dd` | Có | Không | Không |
| **Quản lý người dùng (`FormUserManagement`)** | `/api/users`, `reset-password`, `toggle-lock` | Có | Không | Không |

### Checklist tự kiểm tra GUI nhanh trên Visual Studio (`NOT TESTED (GUI)`)
- [ ] Khởi chạy đồng thời `MiniSupermarket.API` (`https://localhost:7246`) và `MiniSupermarket.WinForms` bằng `F5`.
- [ ] Đăng nhập `admin` / `123456` → vào thẳng `FormMainShell`, thấy đủ 6 nút Sidebar, mặc định mở `FormCategoryManagement`.
- [ ] Mở **Quản lý người dùng** → tạo tài khoản thủ kho `ware01` / `123456` (`Warehouse`), thử đặt lại mật khẩu & khóa/mở khóa.
- [ ] Mở **Báo cáo doanh thu** → chọn ngày `01/03/2026` → kiểm tra 3 KPI (`2` hóa đơn, `140,000 đ`, *Trà Ô Long Tea+ Plus*).
- [ ] Đăng xuất → đăng nhập `cashier` / `123456` → Sidebar chỉ còn `POS` & `Khách hàng`, mặc định mở `FormPos`; quét mã `8935001000001` + Enter, nhập tiền khách đưa, bấm `F9` thanh toán.
- [ ] Đăng xuất → đăng nhập `ware01` / `123456` → Sidebar chỉ còn `Nhóm hàng` & `Sản phẩm`, mặc định mở `FormProductManagement`.

### Các lưu ý tồn đọng (Known Notes)
- Đã khắc phục `UserId = 1` thành `"Võ Hoài Ân"`, đồng bộ thương hiệu **Siêu thị Mini Family Fresh** trên toàn bộ WinForms & Swagger UI, và cập nhật 15 địa chỉ mới (2 cấp, bỏ Quận) qua Migration `UpdateCustomerAddresses`.
- `OrdersController` hiện **chưa** tự động cộng/trừ `RewardPoints` của khách hàng khi lập hoặc hủy hóa đơn (chờ thống nhất công thức quy đổi điểm).
- `Mini-SuperMarket-vohoaian.AppHost` còn 2 cảnh báo Aspire `9.2.1` (`NU1904`/`NU1903`) ngoài phạm vi Lab 4.

---

## 10. Hướng dẫn Commit & Push nhánh `buoi-4` bằng Visual Studio

1. Trong Visual Studio, mở cửa sổ **Git Changes** (`Ctrl + 0, Ctrl + G`).
2. Kiểm tra nhánh hiện tại ở góc trên/dưới là **`buoi-4`**.
3. Rà soát danh sách file thay đổi (đảm bảo **không** stage thư mục tạm `bin/` / `obj/` hay file chứa bí mật production).
4. Nhập commit message rõ ràng (ví dụ: `feat(lab4): add FormMainShell, 3-role RBAC, UsersController, FormQuickReport and embedded POS`).
5. Nhấn **Commit All**, sau đó nhấn **Push** (mũi tên hướng lên ↑) để đẩy lên nhánh `origin/buoi-4`.

---

## 11. Thông tin Tác giả

- **Họ tên sinh viên:** Võ Hoài Ân
- **Mã sinh viên:** `2124110230`
- **Lớp học phần:** `CCQ2411E`
- **Môn học:** Lập trình Ứng dụng .NET Core (`229162`)
