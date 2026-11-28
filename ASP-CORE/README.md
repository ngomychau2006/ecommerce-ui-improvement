# BÀI TẬP CÁ NHÂN – ASP.NET CORE MVC

## 1. Giới thiệu dự án

Đây là dự án bài tập cá nhân thuộc học phần Lập trình ứng dụng Web với ASP.NET Core. Dự án xây dựng website quản lý phim, thể loại phim và hỗ trợ quy trình mua hàng trực tuyến.

**Thông tin sinh viên:**
- Họ và tên: Ngô Mỹ Châu
- MSSV: 31241027476
- Repository: https://github.com/ngomychau2006/ecommerce-ui-improvement

## 2. Công nghệ sử dụng

- ASP.NET Core MVC
- C# 
- .NET 10
- Entity Framework Core
- SQL Server
- HTML, CSS, JavaScript, Bootstrap
- Visual Studio Code

## 3. Các chức năng chính

- Quản lý phim: thêm, xem, chỉnh sửa và xóa thông tin phim.
- Quản lý thể loại phim: quản lý danh sách thể loại.
- Tải lên và hiển thị hình ảnh phim.
- Giỏ hàng: thêm sản phẩm, cập nhật số lượng và tính tổng tiền.
- Thanh toán: nhập thông tin nhận hàng và xác nhận đơn hàng.
- Gửi email xác nhận đơn hàng.
- Giao diện website hỗ trợ hiển thị trên nhiều kích thước màn hình.

## 4. Cấu trúc thư mục

```text
ASP-CORE/
├── README.md
├── SourceCode/
│   ├── Areas/
│   ├── Controllers/
│   ├── Data/
│   ├── Migrations/
│   ├── Models/
│   ├── Views/
│   ├── wwwroot/
│   ├── Program.cs
│   ├── appsettings.example.json
│   └── ...
└── Report/
    ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
    └── images/
```

## 5. Hướng dẫn cài đặt và chạy chương trình

**Yêu cầu môi trường:**
- Cài đặt .NET SDK 10.
- Cài đặt Visual Studio Code.
- Có cấu hình cơ sở dữ liệu SQL Server phù hợp.

**Các bước thực hiện:**

Bước 1: Clone repository về máy tính.

Bước 2: Mở thư mục `ASP-CORE/SourceCode` bằng Visual Studio Code.

Bước 3: Khôi phục các package cần thiết:

```bash
dotnet restore
```

Bước 4: Sao chép file `appsettings.example.json` thành `appsettings.json` và điền thông tin kết nối cơ sở dữ liệu, email của bạn.

Bước 5: Chạy chương trình:

```bash
dotnet run
```

Bước 6: Mở địa chỉ Localhost được hiển thị trong Terminal để truy cập website.

## 6. Cấu hình và bảo mật

Các thông tin nhạy cảm như mật khẩu SQL Server, Gmail App Password và connection string thực tế không được công khai trên GitHub.

Người chạy dự án cần tự cấu hình các thông tin này trong file `appsettings.json` của môi trường cá nhân. File cấu hình thực tế đã được loại khỏi Git bằng `.gitignore`.

## 7. Báo cáo và minh chứng

Báo cáo bài tập và hình ảnh minh chứng được lưu trong thư mục `Report`.

- Báo cáo: `BaiTap_CaNhan_ASP_CORE_LMS.docx`
- Hình ảnh minh chứng: `Report/images/`

## 8. Thông tin repository

GitHub: https://github.com/ngomychau2006/ecommerce-ui-improvement

Thư mục source code: `ASP-CORE/SourceCode`
