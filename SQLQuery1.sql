-- Tạo database KTX
CREATE DATABASE KTX
GO

USE KTX
GO

-- Bảng Khu (Dành cho nam/nữ)
CREATE TABLE Khu (
    MaKhu NVARCHAR(10) PRIMARY KEY,
    TenKhu NVARCHAR(100) NOT NULL,
    LoaiKhu NVARCHAR(20) NOT NULL -- 'Nam', 'Nữ'
)
GO

-- Bảng Tòa nhà
CREATE TABLE ToaNha (
    MaToa NVARCHAR(10) PRIMARY KEY,
    TenToa NVARCHAR(100) NOT NULL,
    MaKhu NVARCHAR(10),
    SoTang INT,
    FOREIGN KEY (MaKhu) REFERENCES Khu(MaKhu)
)
GO

-- Bảng Phòng
CREATE TABLE Phong (
    MaPhong NVARCHAR(10) PRIMARY KEY,
    TenPhong NVARCHAR(50) NOT NULL,
    MaToa NVARCHAR(10),
    Tang INT,
    SucChua INT,
    DangSuDung INT DEFAULT 0,
    GiaPhong DECIMAL(10,2),
    TrangThai NVARCHAR(20) DEFAULT N'Còn trống', -- 'Còn trống', 'Đầy', 'Bảo trì'
    HinhAnh NVARCHAR(255),
    FOREIGN KEY (MaToa) REFERENCES ToaNha(MaToa)
)
GO

-- Bảng Sinh viên
CREATE TABLE SinhVien (
    MaSV NVARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(10),
    NgaySinh DATE,
    QueQuan NVARCHAR(200),
    SDT NVARCHAR(15),
    Email NVARCHAR(100),
    Lop NVARCHAR(50),
    Khoa NVARCHAR(100),
    HinhAnh NVARCHAR(255)
)
GO

-- Bảng Hợp đồng thuê phòng
CREATE TABLE HopDong (
    MaHD NVARCHAR(10) PRIMARY KEY,
    MaSV NVARCHAR(10),
    MaPhong NVARCHAR(10),
    NgayBatDau DATE,
    NgayKetThuc DATE,
    TrangThai NVARCHAR(20) DEFAULT N'Đang thuê', -- 'Đang thuê', 'Đã kết thúc'
    FOREIGN KEY (MaSV) REFERENCES SinhVien(MaSV),
    FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong)
)
GO

-- Insert dữ liệu mẫu
INSERT INTO Khu VALUES 
('KH01', N'Khu A - Nam', N'Nam'),
('KH02', N'Khu B - Nữ', N'Nữ')

INSERT INTO ToaNha VALUES 
('T01', N'Tòa A1', 'KH01', 5),
('T02', N'Tòa A2', 'KH01', 5),
('T03', N'Tòa B1', 'KH02', 4),
('T04', N'Tòa B2', 'KH02', 4)

INSERT INTO Phong VALUES 
('P001', N'A1-101', 'T01', 1, 4, 2, 500000, N'Còn trống', 'phong1.jpg'),
('P002', N'A1-102', 'T01', 1, 4, 0, 500000, N'Còn trống', 'phong2.jpg'),
('P003', N'A1-201', 'T01', 2, 4, 4, 500000, N'Đầy', 'phong3.jpg'),
('P004', N'A2-101', 'T02', 1, 6, 3, 600000, N'Còn trống', 'phong4.jpg'),
('P005', N'B1-101', 'T03', 1, 4, 1, 450000, N'Còn trống', 'phong5.jpg'),
('P006', N'B1-201', 'T03', 2, 4, 0, 450000, N'Bảo trì', 'phong6.jpg')

INSERT INTO SinhVien VALUES 
('SV001', N'Nguyễn Văn An', N'Nam', '2002-03-15', N'Hà Nội', '0123456789', 'an@email.com', N'CNTT01', N'Công nghệ thông tin', 'sv1.jpg'),
('SV002', N'Trần Thị Bình', N'Nữ', '2002-07-20', N'TP.HCM', '0987654321', 'binh@email.com', N'KT01', N'Kinh tế', 'sv2.jpg')