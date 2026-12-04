-- ============================================================================
-- BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BilliardsDB)
-- Sinh viên: Nguyễn Hải Nam - MSSV: 24810310617 - Lớp: D19CNPM3
-- ============================================================================

USE master;
GO

IF DB_ID(N'BilliardsDB') IS NOT NULL
BEGIN
    ALTER DATABASE BilliardsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BilliardsDB;
END
GO

CREATE DATABASE BilliardsDB;
GO

USE BilliardsDB;
GO

-- ============================================================================
-- 1. TẠO CẤU TRÚC 4 BẢNG & RÀNG BUỘC
-- ============================================================================

-- 1.1. Bảng BanBida (Danh sách bàn chơi)
CREATE TABLE BanBida (
    MaBan       INT PRIMARY KEY IDENTITY(1,1),
    TenBan      NVARCHAR(50)    NOT NULL,
    LoaiBan     NVARCHAR(30)    NOT NULL,
    GiaTheoGio  DECIMAL(18,2)   NOT NULL CHECK (GiaTheoGio > 0),
    TrangThai   NVARCHAR(20)    NOT NULL DEFAULT N'Trống'
                CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

-- 1.2. Bảng MenuDichVu (Đồ ăn, nước uống, phụ kiện)
CREATE TABLE MenuDichVu (
    MaDV        INT PRIMARY KEY IDENTITY(1,1),
    TenDV       NVARCHAR(100)   NOT NULL,
    LoaiDV      NVARCHAR(30)    NOT NULL
                CHECK (LoaiDV IN (N'Đồ uống', N'Đồ ăn', N'Phụ kiện')),
    DonGia      DECIMAL(18,2)   NOT NULL CHECK (DonGia >= 0),
    TonKho      INT             NOT NULL DEFAULT 0 CHECK (TonKho >= 0)
);
GO

-- 1.3. Bảng HoaDon (Hóa đơn tính tiền)
CREATE TABLE HoaDon (
    MaHD        INT PRIMARY KEY IDENTITY(1,1),
    MaBan       INT             NOT NULL FOREIGN KEY REFERENCES BanBida(MaBan),
    GioBatDau   DATETIME        NOT NULL,
    GioKetThuc  DATETIME        NULL,
    TienGioChoi DECIMAL(18,2)   NOT NULL DEFAULT 0 CHECK (TienGioChoi >= 0),
    TienDichVu  DECIMAL(18,2)   NOT NULL DEFAULT 0 CHECK (TienDichVu >= 0),
    GiamGia     DECIMAL(18,2)   NOT NULL DEFAULT 0 CHECK (GiamGia >= 0),
    TrangThai   BIT             NOT NULL DEFAULT 0 -- 0: Chưa thanh toán (Đang mở), 1: Đã thanh toán
);
GO

-- 1.4. Bảng ChiTietHoaDon (Chi tiết dịch vụ gọi thêm)
CREATE TABLE ChiTietHoaDon (
    MaHD        INT             NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaDV        INT             NOT NULL FOREIGN KEY REFERENCES MenuDichVu(MaDV),
    SoLuong     INT             NOT NULL CHECK (SoLuong > 0),
    DonGia      DECIMAL(18,2)   NOT NULL CHECK (DonGia >= 0),
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaDV)
);
GO

-- ============================================================================
-- 2. DỮ LIỆU MẪU - BÀN BIDA (12 bàn: 6 Pool, 4 Carom, 2 Snooker VIP)
-- ============================================================================
INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01',          N'Pool (Lỗ)',       60000,  N'Đang chơi'), -- MaBan = 1
(N'Bàn Lỗ 02',          N'Pool (Lỗ)',       60000,  N'Trống'),     -- MaBan = 2
(N'Bàn Lỗ 03',          N'Pool (Lỗ)',       60000,  N'Đang chơi'), -- MaBan = 3
(N'Bàn Lỗ 04',          N'Pool (Lỗ)',       60000,  N'Trống'),     -- MaBan = 4
(N'Bàn Lỗ 05',          N'Pool (Lỗ)',       60000,  N'Trống'),     -- MaBan = 5
(N'Bàn Lỗ 06',          N'Pool (Lỗ)',       60000,  N'Bảo trì'),   -- MaBan = 6
(N'Bàn Carom 01',       N'Carom (Phăng)',   80000,  N'Đang chơi'), -- MaBan = 7
(N'Bàn Carom 02',       N'Carom (Phăng)',   80000,  N'Trống'),     -- MaBan = 8
(N'Bàn Carom 03',       N'Carom (Phăng)',   80000,  N'Trống'),     -- MaBan = 9
(N'Bàn Carom 04',       N'Carom (Phăng)',   80000,  N'Trống'),     -- MaBan = 10
(N'Bàn Snooker VIP 01', N'Snooker',         120000, N'Trống'),     -- MaBan = 11
(N'Bàn Snooker VIP 02', N'Snooker',         120000, N'Trống');     -- MaBan = 12
GO

-- ============================================================================
-- 3. DỮ LIỆU MẪU - MENU DỊCH VỤ (Đồ uống, Đồ ăn, Phụ kiện)
-- Bao gồm một số mặt hàng Đồ uống/Đồ ăn có TonKho <= 10 để kiểm thử cảnh báo kho
-- ============================================================================
INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting Dâu',  N'Đồ uống',  15000,  4),   -- MaDV = 1  (Cảnh báo gấp)
(N'Bò húc (RedBull Thái)',    N'Đồ uống',  18000,  7),   -- MaDV = 2  (Sắp hết)
(N'Cà phê sữa đá',            N'Đồ uống',  25000,  45),  -- MaDV = 3
(N'Trà đào cam sả',           N'Đồ uống',  30000,  9),   -- MaDV = 4  (Sắp hết)
(N'Nước suối Aquafina',       N'Đồ uống',  10000,  80),  -- MaDV = 5
(N'Bia Tiger lon',            N'Đồ uống',  25000,  60),  -- MaDV = 6
(N'Coca-Cola lon',            N'Đồ uống',  15000,  50),  -- MaDV = 7
(N'Mì xào bò trứng',          N'Đồ ăn',    45000,  5),   -- MaDV = 8  (Cảnh báo gấp)
(N'Cơm chiên dương châu',     N'Đồ ăn',    40000,  8),   -- MaDV = 9  (Sắp hết)
(N'Khoai tây chiên bơ tỏi',   N'Đồ ăn',    35000,  28),  -- MaDV = 10
(N'Khô gà lá chanh',          N'Đồ ăn',    30000,  10),  -- MaDV = 11 (Sắp hết - mốc 10)
(N'Xúc xích Đức nướng',       N'Đồ ăn',    35000,  22),  -- MaDV = 12
(N'Thuê gậy Carbon Pro',      N'Phụ kiện', 50000,  12),  -- MaDV = 13 (Không trừ kho)
(N'Thuê gậy phá (Break Cue)', N'Phụ kiện', 30000,  8),   -- MaDV = 14 (Không trừ kho)
(N'Phấn bida cao cấp (Lơ)',   N'Phụ kiện', 15000,  20);  -- MaDV = 15 (Không trừ kho)
GO

-- ============================================================================
-- 4. DỮ LIỆU MẪU - HÓA ĐƠN LỊCH SỬ (7 NGÀY GẦN NHẤT - ĐÃ THANH TOÁN)
-- Dùng ngày tương đối theo GETDATE() để báo cáo thống kê luôn có dữ liệu đẹp
-- ============================================================================
DECLARE @Today DATETIME = CAST(CAST(GETDATE() AS DATE) AS DATETIME);

-- Ngày -6 (4 hóa đơn)
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1,  DATEADD(MINUTE, 9*60+15,  DATEADD(DAY, -6, @Today)), DATEADD(MINUTE, 11*60+15, DATEADD(DAY, -6, @Today)), 120000, 0, 0,     1), -- HD 1 (Sáng)
(7,  DATEADD(MINUTE, 14*60+0,  DATEADD(DAY, -6, @Today)), DATEADD(MINUTE, 16*60+30, DATEADD(DAY, -6, @Today)), 200000, 0, 20000, 1), -- HD 2 (Chiều)
(2,  DATEADD(MINUTE, 19*60+0,  DATEADD(DAY, -6, @Today)), DATEADD(MINUTE, 21*60+30, DATEADD(DAY, -6, @Today)), 150000, 0, 0,     1), -- HD 3 (Tối)
(11, DATEADD(MINUTE, 20*60+0,  DATEADD(DAY, -6, @Today)), DATEADD(MINUTE, 22*60+0,  DATEADD(DAY, -6, @Today)), 240000, 0, 30000, 1), -- HD 4 (Tối)

-- Ngày -5 (4 hóa đơn)
(3,  DATEADD(MINUTE, 9*60+30,  DATEADD(DAY, -5, @Today)), DATEADD(MINUTE, 11*60+0,  DATEADD(DAY, -5, @Today)), 90000,  0, 0,     1), -- HD 5 (Sáng)
(8,  DATEADD(MINUTE, 13*60+30, DATEADD(DAY, -5, @Today)), DATEADD(MINUTE, 16*60+0,  DATEADD(DAY, -5, @Today)), 200000, 0, 0,     1), -- HD 6 (Chiều)
(4,  DATEADD(MINUTE, 18*60+30, DATEADD(DAY, -5, @Today)), DATEADD(MINUTE, 21*60+30, DATEADD(DAY, -5, @Today)), 180000, 0, 15000, 1), -- HD 7 (Tối)
(12, DATEADD(MINUTE, 19*60+30, DATEADD(DAY, -5, @Today)), DATEADD(MINUTE, 22*60+0,  DATEADD(DAY, -5, @Today)), 300000, 0, 0,     1), -- HD 8 (Tối)

-- Ngày -4 (5 hóa đơn)
(1,  DATEADD(MINUTE, 8*60+45,  DATEADD(DAY, -4, @Today)), DATEADD(MINUTE, 10*60+45, DATEADD(DAY, -4, @Today)), 120000, 0, 0,     1), -- HD 9 (Sáng)
(5,  DATEADD(MINUTE, 14*60+15, DATEADD(DAY, -4, @Today)), DATEADD(MINUTE, 16*60+45, DATEADD(DAY, -4, @Today)), 150000, 0, 0,     1), -- HD 10 (Chiều)
(9,  DATEADD(MINUTE, 15*60+0,  DATEADD(DAY, -4, @Today)), DATEADD(MINUTE, 17*60+30, DATEADD(DAY, -4, @Today)), 200000, 0, 20000, 1), -- HD 11 (Chiều)
(2,  DATEADD(MINUTE, 19*60+15, DATEADD(DAY, -4, @Today)), DATEADD(MINUTE, 22*60+15, DATEADD(DAY, -4, @Today)), 180000, 0, 0,     1), -- HD 12 (Tối)
(11, DATEADD(MINUTE, 20*60+30, DATEADD(DAY, -4, @Today)), DATEADD(MINUTE, 23*60+0,  DATEADD(DAY, -4, @Today)), 300000, 0, 25000, 1), -- HD 13 (Tối)

-- Ngày -3 (5 hóa đơn)
(2,  DATEADD(MINUTE, 10*60+0,  DATEADD(DAY, -3, @Today)), DATEADD(MINUTE, 11*60+45, DATEADD(DAY, -3, @Today)), 105000, 0, 0,     1), -- HD 14 (Sáng)
(7,  DATEADD(MINUTE, 13*60+0,  DATEADD(DAY, -3, @Today)), DATEADD(MINUTE, 15*60+30, DATEADD(DAY, -3, @Today)), 200000, 0, 0,     1), -- HD 15 (Chiều)
(3,  DATEADD(MINUTE, 18*60+15, DATEADD(DAY, -3, @Today)), DATEADD(MINUTE, 21*60+15, DATEADD(DAY, -3, @Today)), 180000, 0, 0,     1), -- HD 16 (Tối)
(10, DATEADD(MINUTE, 19*60+30, DATEADD(DAY, -3, @Today)), DATEADD(MINUTE, 22*60+0,  DATEADD(DAY, -3, @Today)), 200000, 0, 15000, 1), -- HD 17 (Tối)
(12, DATEADD(MINUTE, 20*60+0,  DATEADD(DAY, -3, @Today)), DATEADD(MINUTE, 22*60+30, DATEADD(DAY, -3, @Today)), 300000, 0, 0,     1), -- HD 18 (Tối)

-- Ngày -2 (5 hóa đơn)
(4,  DATEADD(MINUTE, 9*60+0,   DATEADD(DAY, -2, @Today)), DATEADD(MINUTE, 11*60+30, DATEADD(DAY, -2, @Today)), 150000, 0, 0,     1), -- HD 19 (Sáng)
(1,  DATEADD(MINUTE, 14*60+0,  DATEADD(DAY, -2, @Today)), DATEADD(MINUTE, 17*60+0,  DATEADD(DAY, -2, @Today)), 180000, 0, 10000, 1), -- HD 20 (Chiều)
(8,  DATEADD(MINUTE, 18*60+45, DATEADD(DAY, -2, @Today)), DATEADD(MINUTE, 21*60+45, DATEADD(DAY, -2, @Today)), 240000, 0, 0,     1), -- HD 21 (Tối)
(5,  DATEADD(MINUTE, 19*60+30, DATEADD(DAY, -2, @Today)), DATEADD(MINUTE, 22*60+30, DATEADD(DAY, -2, @Today)), 180000, 0, 0,     1), -- HD 22 (Tối)
(11, DATEADD(MINUTE, 20*60+15, DATEADD(DAY, -2, @Today)), DATEADD(MINUTE, 23*60+15, DATEADD(DAY, -2, @Today)), 360000, 0, 40000, 1), -- HD 23 (Tối)

-- Ngày -1 (6 hóa đơn - cao điểm cuối tuần)
(1,  DATEADD(MINUTE, 9*60+0,   DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 11*60+30, DATEADD(DAY, -1, @Today)), 150000, 0, 0,     1), -- HD 24 (Sáng)
(2,  DATEADD(MINUTE, 13*60+15, DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 16*60+15, DATEADD(DAY, -1, @Today)), 180000, 0, 0,     1), -- HD 25 (Chiều)
(7,  DATEADD(MINUTE, 15*60+0,  DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 17*60+30, DATEADD(DAY, -1, @Today)), 200000, 0, 0,     1), -- HD 26 (Chiều)
(3,  DATEADD(MINUTE, 18*60+30, DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 21*60+30, DATEADD(DAY, -1, @Today)), 180000, 0, 0,     1), -- HD 27 (Tối)
(9,  DATEADD(MINUTE, 19*60+0,  DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 22*60+0,  DATEADD(DAY, -1, @Today)), 240000, 0, 20000, 1), -- HD 28 (Tối)
(11, DATEADD(MINUTE, 19*60+45, DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 22*60+45, DATEADD(DAY, -1, @Today)), 360000, 0, 30000, 1), -- HD 29 (Tối)

-- Hôm nay (3 hóa đơn đã thanh toán từ sáng/đầu ngày)
(2,  DATEADD(MINUTE, 8*60+15,  @Today),                   DATEADD(MINUTE, 10*60+0,  @Today),                   105000, 0, 0,     1), -- HD 30 (Sáng)
(8,  DATEADD(MINUTE, 8*60+30,  @Today),                   DATEADD(MINUTE, 10*60+15, @Today),                   140000, 0, 0,     1), -- HD 31 (Sáng)
(12, DATEADD(MINUTE, 8*60+0,   @Today),                   DATEADD(MINUTE, 10*60+0,  @Today),                   240000, 0, 20000, 1); -- HD 32 (Sáng)

-- Chi tiết dịch vụ cho 32 hóa đơn đã thanh toán
INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
-- HD 1..4
(1, 1, 3, 15000), (1, 8, 1, 45000), (1, 15, 1, 15000),
(2, 2, 4, 18000), (2, 10, 2, 35000), (2, 13, 1, 50000),
(3, 1, 4, 15000), (3, 6, 4, 25000), (3, 11, 2, 30000),
(4, 3, 2, 25000), (4, 8, 2, 45000), (4, 13, 2, 50000),
-- HD 5..8
(5, 3, 2, 25000), (5, 5, 2, 10000),
(6, 1, 3, 15000), (6, 2, 2, 18000), (6, 9, 2, 40000),
(7, 6, 5, 25000), (7, 10, 2, 35000), (7, 12, 2, 35000),
(8, 1, 4, 15000), (8, 8, 2, 45000), (8, 13, 2, 50000), (8, 4, 2, 30000),
-- HD 9..13
(9,  3, 3, 25000), (9,  8, 1, 45000),
(10, 1, 4, 15000), (10, 7, 2, 15000), (10, 10, 1, 35000),
(11, 2, 3, 18000), (11, 9, 2, 40000), (11, 14, 1, 30000),
(12, 1, 5, 15000), (12, 6, 4, 25000), (12, 11, 2, 30000),
(13, 2, 4, 18000), (13, 8, 3, 45000), (13, 13, 2, 50000),
-- HD 14..18
(14, 3, 2, 25000), (14, 4, 2, 30000),
(15, 1, 4, 15000), (15, 10, 2, 35000), (15, 15, 1, 15000),
(16, 1, 5, 15000), (16, 6, 3, 25000), (16, 8, 2, 45000),
(17, 2, 4, 18000), (17, 12, 2, 35000), (17, 13, 1, 50000),
(18, 6, 6, 25000), (18, 8, 2, 45000), (18, 13, 2, 50000),
-- HD 19..23
(19, 3, 3, 25000), (19, 5, 3, 10000), (19, 9, 1, 40000),
(20, 1, 4, 15000), (20, 2, 3, 18000), (20, 10, 2, 35000),
(21, 6, 5, 25000), (21, 8, 2, 45000), (21, 11, 2, 30000),
(22, 1, 6, 15000), (22, 7, 3, 15000), (22, 12, 2, 35000),
(23, 2, 4, 18000), (23, 8, 3, 45000), (23, 13, 2, 50000), (23, 4, 2, 30000),
-- HD 24..29
(24, 3, 3, 25000), (24, 1, 2, 15000), (24, 8, 2, 45000),
(25, 1, 4, 15000), (25, 4, 3, 30000), (25, 10, 2, 35000),
(26, 2, 4, 18000), (26, 9, 2, 40000), (26, 13, 1, 50000),
(27, 6, 6, 25000), (27, 1, 4, 15000), (27, 11, 2, 30000),
(28, 2, 5, 18000), (28, 8, 2, 45000), (28, 12, 2, 35000),
(29, 6, 4, 25000), (29, 8, 3, 45000), (29, 13, 2, 50000), (29, 14, 1, 30000),
-- HD 30..32
(30, 3, 2, 25000), (30, 1, 2, 15000), (30, 8, 1, 45000),
(31, 2, 3, 18000), (31, 4, 2, 30000), (31, 10, 1, 35000),
(32, 3, 2, 25000), (32, 8, 2, 45000), (32, 13, 1, 50000);

-- Đồng bộ chính xác TienDichVu cho các hóa đơn đã thanh toán
UPDATE hd
SET hd.TienDichVu = ISNULL((
    SELECT SUM(ct.SoLuong * ct.DonGia)
    FROM ChiTietHoaDon ct
    WHERE ct.MaHD = hd.MaHD
), 0)
FROM HoaDon hd
WHERE hd.TrangThai = 1;
GO

-- ============================================================================
-- 5. DỮ LIỆU MẪU - 3 HÓA ĐƠN ĐANG MỞ (TrangThai = 0) CHO CÁC BÀN ĐANG CHƠI
-- ============================================================================
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1, DATEADD(MINUTE, -74, GETDATE()), NULL, 0, 0, 0, 0), -- MaHD = 33 (Bàn Lỗ 01)
(3, DATEADD(MINUTE, -38, GETDATE()), NULL, 0, 0, 0, 0), -- MaHD = 34 (Bàn Lỗ 03)
(7, DATEADD(MINUTE, -56, GETDATE()), NULL, 0, 0, 0, 0); -- MaHD = 35 (Bàn Carom 01)

INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
(33, 1,  2, 15000),  -- 2 Nước tăng lực Sting Dâu
(33, 8,  1, 45000),  -- 1 Mì xào bò trứng
(33, 13, 1, 50000),  -- 1 Thuê gậy Carbon Pro (Phụ kiện - không trừ kho)
(34, 3,  2, 25000),  -- 2 Cà phê sữa đá
(34, 10, 1, 35000),  -- 1 Khoai tây chiên bơ tỏi
(35, 2,  2, 18000),  -- 2 Bò húc (RedBull Thái)
(35, 6,  3, 25000),  -- 3 Bia Tiger lon
(35, 15, 1, 15000);  -- 1 Phấn bida cao cấp (Lơ)
GO

-- Kiểm tra nhanh dữ liệu vừa khởi tạo
SELECT N'BanBida' AS Bang, COUNT(*) AS SoBanGhi FROM BanBida
UNION ALL SELECT N'MenuDichVu', COUNT(*) FROM MenuDichVu
UNION ALL SELECT N'HoaDon (Da thanh toan)', COUNT(*) FROM HoaDon WHERE TrangThai = 1
UNION ALL SELECT N'HoaDon (Dang mo)', COUNT(*) FROM HoaDon WHERE TrangThai = 0
UNION ALL SELECT N'ChiTietHoaDon', COUNT(*) FROM ChiTietHoaDon;
GO
