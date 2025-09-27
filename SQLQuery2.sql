CREATE TABLE TaiKhoan (
    TenDangNhap NVARCHAR(50) PRIMARY KEY,
    MatKhau NVARCHAR(256) NOT NULL, -- Sẽ lưu mật khẩu đã được mã hóa
    HoTen NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100)
)
INSERT INTO TaiKhoan(TenDangNhap, MatKhau, HoTen, Email)
VALUES ('admin', '123', N'Quản Trị Viên', 'admin@email.com')