# 📦 Depot_Manager

**Depot_Manager** là ứng dụng quản lý kho hàng viết bằng **C# WinForms** trên nền **.NET 8**, hỗ trợ các chức năng cơ bản như đăng nhập, tìm kiếm sản phẩm, và phân quyền. Đây là một đồ án học tập được triển khai với kiến trúc client-server và có thể mở rộng ra thực tế.

---

## ✨ Tính năng chính

- ✅ Giao diện người dùng thân thiện (UI WinForms kéo thả)
- ✅ Quản lý người dùng: đăng nhập / đăng xuất / xác thực
- ✅ Tìm kiếm sản phẩm thông minh theo SKU, tên, có phân biệt hoa thường
- ✅ Phân quyền tính năng (ẩn/hiện chức năng khi chưa đăng nhập)
- ✅ Giao diện chia tab: Home, Products, Login
- 🚧 Chức năng quản lý phiếu xuất / nhập kho (đang phát triển)

---

## 🖥️ Giao diện

| Đăng nhập | Tìm kiếm sản phẩm |
|----------|------------------|
| ![Login](screenshots/login.png) | ![Search](screenshots/search.png) |

---

## ⚙️ Công nghệ sử dụng

| Thành phần | Mô tả |
|-----------|-------|
| `C#` | Ngôn ngữ lập trình chính |
| `.NET 8` | Nền tảng ứng dụng (WinForms Desktop) |
| `SQL Server` | Cơ sở dữ liệu quan hệ |
| `Entity Framework Core` | ORM để thao tác với dữ liệu |
| `Visual Studio 2022` | IDE để phát triển dự án |
| `Git + GitHub` | Quản lý mã nguồn và cộng tác |

---

## 🏗️ Cấu trúc thư mục
Depot_Manager/
├── Form1.cs // Code xử lý logic
├── Form1.Designer.cs // Giao diện thiết kế
├── Program.cs // Điểm khởi động chương trình
├── Models/ // (Tuỳ chọn) Chứa class Product, User...
├── Database/ // (Tuỳ chọn) Script tạo DB, Seed
├── README.md // Tài liệu này
└── .gitignore // File Git cần bỏ qua


---

## 🚀 Hướng dẫn cài đặt và chạy

> ⚠ Yêu cầu:  
> - Visual Studio 2022 trở lên  
> - SQL Server (Express/Developer)  
> - .NET 8 SDK

### Bước 1: Clone dự án

```bash
git clone https://github.com/MinhNguyen2xx6/Depot_Manager.git
cd Depot_Manager
### Bước 2: Mở project bằng Visual Studio

File: Depot_Manager.sln

Chạy với cấu hình Debug, chọn Any CPU

### Bước 3: Kết nối CSDL

Sửa chuỗi kết nối trong Program.cs hoặc App.config (nếu có)

"Server=localhost;Database=DepotDB;Trusted_Connection=True;"


Chạy file Database/create_script.sql nếu có

🔍 Tài khoản demo
Tên đăng nhập	Mật khẩu
admin	123456

