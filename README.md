# BookStore - Phiên bản MVP (.NET 8 ASP.NET Core + SQLite)

Ứng dụng web bán sách trực tuyến (Minimum Viable Product) được xây dựng trên nền tảng **ASP.NET Core 8**, **Entity Framework Core (SQLite)** và **Bootstrap 5**.

## 1. Các tính năng đã triển khai trong bản MVP
* **Khách hàng:**
  * Đăng ký tài khoản mới và đăng nhập (phân quyền Customer / Admin).
  * Xem danh sách sách, lọc theo thể loại, tìm kiếm theo tên sách hoặc tác giả, xem chi tiết sách.
  * Thêm sách vào giỏ hàng, cập nhật số lượng, xóa sản phẩm.
  * Đặt hàng thanh toán khi nhận hàng (COD) và tự động trừ số lượng tồn kho.
  * Xem lại lịch sử các đơn hàng đã đặt.
* **Quản trị viên (Admin):**
  * Thêm mới, chỉnh sửa thông tin (giá, tồn kho, ảnh bìa) và xóa sách.
  * Xem danh sách toàn bộ đơn hàng và cập nhật trạng thái xử lý (`PENDING` -> `CONFIRMED` -> `SHIPPING` -> `COMPLETED` / `CANCELLED`).

## 2. Hướng dẫn cài đặt và chạy ứng dụng
* **Cách 1 (Chạy bằng Visual Studio):**
  1. Giải nén thư mục `BookStore_MVP_DotNet`.
  2. Mở file `BookStoreMVP.csproj` bằng **Visual Studio 2022**.
  3. Nhấn **F5** (hoặc nút Run) để khởi chạy ứng dụng.
* **Cách 2 (Chạy bằng Terminal / Command Prompt):**
  1. Mở Terminal tại thư mục `BookStore_MVP_DotNet`.
  2. Chạy lệnh:
     ```bash
     dotnet run
     ```
  3. Mở trình duyệt truy cập địa chỉ hiển thị trên màn hình (thường là `http://localhost:5000` hoặc `http://localhost:5xxx`).

*(Cơ sở dữ liệu SQLite `bookstore.db` và dữ liệu sách mẫu sẽ tự động được khởi tạo ngay lần chạy đầu tiên).*

## 3. Tài khoản dùng thử có sẵn
* **Tài khoản Quản trị (Admin):** `admin@bookstore.vn` / Mật khẩu: `admin123`
* **Tài khoản Khách hàng:** `khach@bookstore.vn` / Mật khẩu: `123456`
