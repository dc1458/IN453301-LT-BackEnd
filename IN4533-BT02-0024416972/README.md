# Information
MSSV: 0024416972  
Fullname: Đặng Hoàng Quốc Cường

# PostgreSQL 18.6 - Installation Guide (Windows)

Hướng dẫn cài đặt PostgreSQL 18.6 trên hệ điều hành Windows 64-bit bằng file cài đặt `.exe`.

## 1. Yêu cầu hệ thống

- Hệ điều hành: Windows 10 / Windows 11 (64-bit).
- File cài đặt: `postgresql-18.6-4-windows-x64.exe`.
- Dung lượng ổ đĩa trống đủ để cài đặt PostgreSQL.
- Quyền Administrator trên Windows.

## 2. Chuẩn bị file cài đặt

Tải hoặc chuẩn bị file cài đặt:

```text
    postgresql-18.6-4-windows-x64.exe
```

Nhấn đúp vào file để bắt đầu quá trình cài đặt.

## 3. Các bước cài đặt PostgreSQL

### Bước 1: Khởi chạy trình cài đặt

- Nhấn chuột phải vào file `postgresql-18.6-4-windows-x64.exe`.
- Chọn **Run as administrator**.
- Chờ trình cài đặt PostgreSQL khởi chạy.

### Bước 2: Chọn thư mục cài đặt

Tại màn hình Installation Directory, chọn thư mục cài đặt PostgreSQL.

Ví dụ:

```text
    C:\Program Files\PostgreSQL\18
```

Nhấn **Next** để tiếp tục.

### Bước 3: Chọn các thành phần cài đặt

Tại màn hình Select Components, chọn các thành phần sau:

- PostgreSQL Server: Máy chủ cơ sở dữ liệu PostgreSQL.
- pgAdmin 4: Công cụ quản lý cơ sở dữ liệu giao diện đồ họa.
- Command Line Tools: Các công cụ thao tác PostgreSQL bằng dòng lệnh.
- Stack Builder: Công cụ hỗ trợ cài đặt thêm tiện ích mở rộng (không bắt buộc).

Nhấn **Next** để tiếp tục.

### Bước 4: Chọn thư mục lưu trữ dữ liệu

Chọn thư mục lưu trữ database.

Ví dụ:

```text
C:\Program Files\PostgreSQL\18\data
```

Nhấn **Next**.

### Bước 5: Thiết lập mật khẩu cho tài khoản postgres

Nhập mật khẩu cho tài khoản quản trị mặc định:

```text
Username: postgres
Password: YourPassword
```

Lưu ý:
- Ghi nhớ mật khẩu đã thiết lập.
- Không chia sẻ mật khẩu cho người khác.
- Không sử dụng mật khẩu mặc định trong môi trường production.

Nhấn **Next**.

### Bước 6: Thiết lập cổng kết nối (Port)

PostgreSQL sử dụng cổng mặc định:

```text
Port: 5432
```

Giữ nguyên cổng mặc định nếu máy tính chưa có ứng dụng khác sử dụng cổng này.

Nhấn **Next**.

### Bước 7: Chọn Locale

Tại màn hình Advanced Options, chọn:

```text
Locale: Default locale
```

Nhấn **Next** để tiếp tục.

### Bước 8: Xác nhận cài đặt

Kiểm tra lại các thông tin đã thiết lập.

Nhấn **Next** để bắt đầu quá trình cài đặt PostgreSQL.

Chờ quá trình cài đặt hoàn tất.

### Bước 9: Hoàn tất cài đặt

Sau khi cài đặt thành công:

- Nhấn **Finish** để đóng trình cài đặt.
- PostgreSQL Server sẽ chạy dưới dạng Windows Service.
- Có thể sử dụng pgAdmin 4 để quản lý database.

## 4. Kiểm tra PostgreSQL sau khi cài đặt

### Cách 1: Kiểm tra bằng Command Prompt

Mở CMD và chạy lệnh:

```bash
psql --version
```

Nếu cài đặt thành công, kết quả sẽ hiển thị phiên bản PostgreSQL, ví dụ:

```text
psql (PostgreSQL) 18.6
```

Nếu CMD không nhận diện lệnh `psql`, hãy sử dụng đường dẫn đầy đủ:

```bash
"C:\Program Files\PostgreSQL\18\bin\psql.exe" --version
```

### Cách 2: Kết nối PostgreSQL bằng CMD

Chạy lệnh:

```bash
psql -U postgres -h localhost -p 5432
```

Nhập mật khẩu đã thiết lập trong quá trình cài đặt.

Nếu kết nối thành công, màn hình sẽ hiển thị:

```text
postgres=#
```

Điều này có nghĩa là bạn đã kết nối thành công đến PostgreSQL Server.

### Cách 3: Kiểm tra bằng pgAdmin 4

1. Mở pgAdmin 4.
2. Tại thanh bên trái, mở mục Servers.
3. Chọn PostgreSQL 18.
4. Nhập mật khẩu tài khoản `postgres` nếu được yêu cầu.
5. Sau khi kết nối thành công, bạn có thể quản lý database, tạo bảng và thực hiện truy vấn SQL.

## 5. Một số lệnh PostgreSQL cơ bản

### Hiển thị danh sách database

```sql
\l
```

### Tạo database mới

```sql
CREATE DATABASE my_database;
```

### Kết nối đến database

```sql
\c my_database
```

### Hiển thị danh sách bảng

```sql
\dt
```

### Xóa database

```sql
DROP DATABASE my_database;
```

### Thoát khỏi PostgreSQL

```sql
\q
```

## 6. Thông tin cấu hình PostgreSQL

| Thông tin | Giá trị |
|---|---|
| Database | PostgreSQL |
| Version | 18.6 |
| Operating System | Windows 64-bit |
| Installation Path | C:\Program Files\PostgreSQL\18 |
| Data Directory | C:\Program Files\PostgreSQL\18\data |
| Default Username | postgres |
| Default Port | 5432 |
| Default Host | localhost |

## 7. Khắc phục một số lỗi thường gặp

### Lỗi 1: Port 5432 đã được sử dụng

Nguyên nhân: Một ứng dụng hoặc PostgreSQL instance khác đang sử dụng cổng 5432.

Cách xử lý:
- Kiểm tra các dịch vụ PostgreSQL đang chạy.
- Nếu cổng 5432 đã được sử dụng, chọn một cổng khác, ví dụ 5433.
- Cập nhật lại thông tin kết nối tương ứng.

### Lỗi 2: CMD không nhận diện lệnh psql

Nguyên nhân: Đường dẫn PostgreSQL chưa được thêm vào biến môi trường PATH.

Cách xử lý:

Thêm đường dẫn sau vào Environment Variables > Path:

```text
C:\Program Files\PostgreSQL\18\bin
```

Sau đó mở lại CMD và chạy:

```bash
psql --version
```

### Lỗi 3: Không thể kết nối đến PostgreSQL Server

Kiểm tra:
- PostgreSQL Service đã được khởi động chưa.
- Port kết nối có chính xác không.
- Username và password có chính xác không.
- Host có đúng là `localhost` không.

Có thể kiểm tra dịch vụ bằng lệnh:

```bash
services.msc
```
