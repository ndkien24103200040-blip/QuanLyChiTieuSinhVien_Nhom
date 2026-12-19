using System;
using System.Data;
using System.Globalization;

namespace QuanLyChiTieuSinhVien
{
    /// <summary>
    /// Phiên bản dùng với Database.cs của nhóm trưởng (SQL Server):
    /// chỉ gọi Database.GetData(sql) và Database.ExecuteQuery(sql) (1 tham số),
    /// KHÔNG cần sửa Database.cs. Chuỗi được escape bằng hàm Q() và gắn tiền tố N để lưu tiếng Việt có dấu.
    /// </summary>
    public static class ViTienDAL
    {
        // Escape chuỗi để đưa vào câu SQL (chặn lỗi dấu nháy và SQL Injection)
        private static string Q(string s)
        {
            if (s == null) return "";
            return s.Replace("'", "''");
        }

        private static string So(decimal v)
        {
            return v.ToString(CultureInfo.InvariantCulture);
        }

        private static int Dem(string sql)
        {
            DataTable dt = Database.GetData(sql);
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        // =====================================================
        //  PHẦN 1: VÍ TIỀN
        // =====================================================

        public static DataTable LayTatCaVi()
        {
            return Database.GetData("SELECT MaVi, TenVi, LoaiVi, SoDu FROM ViTien ORDER BY MaVi");
        }

        public static DataTable TimVi(string tuKhoa)
        {
            string kw = Q((tuKhoa ?? "").Trim());
            string sql = "SELECT MaVi, TenVi, LoaiVi, SoDu FROM ViTien " +
                         "WHERE TenVi LIKE N'%" + kw + "%' OR LoaiVi LIKE N'%" + kw + "%' ORDER BY MaVi";
            return Database.GetData(sql);
        }

        public static int ThemVi(string tenVi, string loaiVi, decimal soDu)
        {
            string sql = "INSERT INTO ViTien (TenVi, LoaiVi, SoDu) VALUES (N'" +
                         Q(tenVi) + "', N'" + Q(loaiVi) + "', " + So(soDu) + ")";
            Database.ExecuteQuery(sql);
            return 1;
        }

        public static int SuaVi(int maVi, string tenVi, string loaiVi, decimal soDu)
        {
            string sql = "UPDATE ViTien SET TenVi = N'" + Q(tenVi) + "', LoaiVi = N'" + Q(loaiVi) +
                         "', SoDu = " + So(soDu) + " WHERE MaVi = " + maVi;
            Database.ExecuteQuery(sql);
            return 1;
        }

        public static int XoaVi(int maVi)
        {
            Database.ExecuteQuery("DELETE FROM ViTien WHERE MaVi = " + maVi);
            return 1;
        }

        /// <summary>Kiểm tra trùng tên ví. maLoaiTru = -1 khi thêm mới, = MaVi đang sửa khi cập nhật.</summary>
        public static bool TonTaiTenVi(string tenVi, int maLoaiTru)
        {
            return Dem("SELECT COUNT(*) FROM ViTien WHERE TenVi = N'" + Q(tenVi) +
                       "' AND MaVi <> " + maLoaiTru) > 0;
        }

        public static int DemGiaoDichTheoVi(int maVi)
        {
            return Dem("SELECT COUNT(*) FROM GiaoDich WHERE MaVi = " + maVi);
        }

        // =====================================================
        //  PHẦN 2: DANH MỤC THU / CHI
        // =====================================================

        public static DataTable LayTatCaDanhMuc()
        {
            return Database.GetData(
                "SELECT MaDanhMuc, TenDanhMuc, LoaiDanhMuc FROM DanhMuc ORDER BY LoaiDanhMuc, TenDanhMuc");
        }

        public static DataTable LayDanhMucTheoLoai(string loai)
        {
            return Database.GetData(
                "SELECT MaDanhMuc, TenDanhMuc, LoaiDanhMuc FROM DanhMuc " +
                "WHERE LoaiDanhMuc = N'" + Q(loai) + "' ORDER BY TenDanhMuc");
        }

        public static DataTable TimDanhMuc(string tuKhoa, string loai)
        {
            string sql = "SELECT MaDanhMuc, TenDanhMuc, LoaiDanhMuc FROM DanhMuc " +
                         "WHERE TenDanhMuc LIKE N'%" + Q((tuKhoa ?? "").Trim()) + "%'";
            if (!string.IsNullOrEmpty(loai))
                sql += " AND LoaiDanhMuc = N'" + Q(loai) + "'";
            sql += " ORDER BY LoaiDanhMuc, TenDanhMuc";
            return Database.GetData(sql);
        }

        public static int ThemDanhMuc(string tenDanhMuc, string loai)
        {
            Database.ExecuteQuery("INSERT INTO DanhMuc (TenDanhMuc, LoaiDanhMuc) VALUES (N'" +
                                  Q(tenDanhMuc) + "', N'" + Q(loai) + "')");
            return 1;
        }

        public static int SuaDanhMuc(int maDanhMuc, string tenDanhMuc, string loai)
        {
            Database.ExecuteQuery("UPDATE DanhMuc SET TenDanhMuc = N'" + Q(tenDanhMuc) +
                                  "', LoaiDanhMuc = N'" + Q(loai) + "' WHERE MaDanhMuc = " + maDanhMuc);
            return 1;
        }

        public static int XoaDanhMuc(int maDanhMuc)
        {
            Database.ExecuteQuery("DELETE FROM DanhMuc WHERE MaDanhMuc = " + maDanhMuc);
            return 1;
        }

        public static bool TonTaiDanhMuc(string tenDanhMuc, string loai, int maLoaiTru)
        {
            return Dem("SELECT COUNT(*) FROM DanhMuc WHERE TenDanhMuc = N'" + Q(tenDanhMuc) +
                       "' AND LoaiDanhMuc = N'" + Q(loai) + "' AND MaDanhMuc <> " + maLoaiTru) > 0;
        }

        public static int DemGiaoDichTheoDanhMuc(int maDanhMuc)
        {
            return Dem("SELECT COUNT(*) FROM GiaoDich WHERE MaDanhMuc = " + maDanhMuc);
        }

        public static int DemHanMucTheoDanhMuc(int maDanhMuc)
        {
            return Dem("SELECT COUNT(*) FROM HanMuc WHERE MaDanhMuc = " + maDanhMuc);
        }
    }
}
