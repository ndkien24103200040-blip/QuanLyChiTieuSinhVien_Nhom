using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyChiTieuSinhVien
{
    public class GiaoDichDAL
    {
        // Tự dùng Database.cs nếu DataSource khớp máy hiện tại (máy Dương / localhost / "."),
        // còn trên máy khác (như máy Đạt dùng SQLEXPRESS) sẽ tự đổi DataSource sang .\SQLEXPRESS mà không sửa Database.cs
        private SqlConnection GetConnection()
        {
            string teamConnStr;
            using (SqlConnection tempConn = Database.GetConnection())
            {
                teamConnStr = tempConn.ConnectionString;
            }

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(teamConnStr);
            string dataSource = (builder.DataSource ?? string.Empty).Trim();

            bool isCurrentMachine =
                dataSource.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase)
                || dataSource.StartsWith(Environment.MachineName + @"\", StringComparison.OrdinalIgnoreCase)
                || dataSource.Equals(".", StringComparison.OrdinalIgnoreCase)
                || dataSource.StartsWith(@".\", StringComparison.OrdinalIgnoreCase)
                || dataSource.StartsWith("(local)", StringComparison.OrdinalIgnoreCase)
                || dataSource.StartsWith("localhost", StringComparison.OrdinalIgnoreCase)
                || dataSource.StartsWith("(localdb)", StringComparison.OrdinalIgnoreCase);

            if (!isCurrentMachine)
            {
                builder.DataSource = @".\SQLEXPRESS";
                return new SqlConnection(builder.ConnectionString);
            }

            return new SqlConnection(teamConnStr);
        }

        // 1. Lấy danh sách Ví tiền kèm số dư hiện tại
        public DataTable GetDanhSachVi()
        {
            string query = @"
                SELECT 
                    MaVi,
                    TenVi,
                    LoaiVi,
                    ISNULL(SoDuHienTai, 0) AS SoDuHienTai,
                    CAST(TenVi + N' (' + FORMAT(ISNULL(SoDuHienTai, 0), 'N0') + N' đ)' AS NVARCHAR(200)) AS HienThiVi
                FROM dbo.ViTien
                ORDER BY MaVi";

            return ExecuteQuery(query);
        }

        // 2. Lấy danh sách Danh mục (lọc theo N'Thu nhập' / N'Chi tiêu' hoặc lấy tất cả)
        public DataTable GetDanhSachDanhMuc(string loaiDanhMuc = null)
        {
            string query = "SELECT MaDanhMuc, TenDanhMuc, LoaiDanhMuc FROM dbo.DanhMuc";

            if (!string.IsNullOrWhiteSpace(loaiDanhMuc))
            {
                query += " WHERE LoaiDanhMuc = @LoaiDanhMuc ORDER BY MaDanhMuc";
                SqlParameter param = new SqlParameter("@LoaiDanhMuc", SqlDbType.NVarChar, 20)
                {
                    Value = loaiDanhMuc.Trim()
                };
                return ExecuteQuery(query, param);
            }

            query += " ORDER BY LoaiDanhMuc, TenDanhMuc";
            return ExecuteQuery(query);
        }

        // 3. Lấy danh sách Giao dịch & Lọc đa điều kiện (Ngày, Ví, Danh mục)
        public DataTable GetDanhSachGiaoDich(DateTime? tuNgay, DateTime? denNgay, int? maVi, int? maDanhMuc)
        {
            string query = @"
                SELECT 
                    gd.MaGiaoDich,
                    gd.NgayThucHien,
                    dm.LoaiDanhMuc,
                    dm.TenDanhMuc,
                    v.TenVi,
                    gd.SoTien,
                    gd.HinhThucThanhToan,
                    gd.GhiChu,
                    gd.AnhHoaDon,
                    gd.MaVi,
                    gd.MaDanhMuc
                FROM dbo.GiaoDich gd
                INNER JOIN dbo.ViTien v ON gd.MaVi = v.MaVi
                INNER JOIN dbo.DanhMuc dm ON gd.MaDanhMuc = dm.MaDanhMuc
                WHERE (@TuNgay IS NULL OR gd.NgayThucHien >= @TuNgay)
                  AND (@DenNgay IS NULL OR gd.NgayThucHien < DATEADD(DAY, 1, @DenNgay))
                  AND (@MaVi IS NULL OR gd.MaVi = @MaVi)
                  AND (@MaDanhMuc IS NULL OR gd.MaDanhMuc = @MaDanhMuc)
                ORDER BY gd.NgayThucHien DESC, gd.MaGiaoDich DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value = tuNgay.HasValue ? (object)tuNgay.Value.Date : DBNull.Value },
                new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value = denNgay.HasValue ? (object)denNgay.Value.Date : DBNull.Value },
                new SqlParameter("@MaVi", SqlDbType.Int) { Value = maVi.HasValue ? (object)maVi.Value : DBNull.Value },
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc.HasValue ? (object)maDanhMuc.Value : DBNull.Value }
            };

            return ExecuteQuery(query, parameters);
        }

        // 4. Thêm giao dịch mới (Trigger SQL sẽ tự động cộng/trừ SoDuHienTai trong ViTien)
        public bool ThemGiaoDich(int maVi, int maDanhMuc, decimal soTien, DateTime ngayThucHien, string hinhThucThanhToan, string ghiChu, string anhHoaDon)
        {
            string query = @"
                INSERT INTO dbo.GiaoDich (NgayThucHien, MaVi, MaDanhMuc, SoTien, HinhThucThanhToan, GhiChu, AnhHoaDon)
                VALUES (@NgayThucHien, @MaVi, @MaDanhMuc, @SoTien, @HinhThucThanhToan, @GhiChu, @AnhHoaDon)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@NgayThucHien", SqlDbType.DateTime) { Value = ngayThucHien },
                new SqlParameter("@MaVi", SqlDbType.Int) { Value = maVi },
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc },
                new SqlParameter("@SoTien", SqlDbType.Decimal) { Precision = 15, Scale = 2, Value = soTien },
                new SqlParameter("@HinhThucThanhToan", SqlDbType.NVarChar, 50) { Value = string.IsNullOrWhiteSpace(hinhThucThanhToan) ? (object)DBNull.Value : hinhThucThanhToan.Trim() },
                new SqlParameter("@GhiChu", SqlDbType.NVarChar, -1) { Value = string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu.Trim() },
                new SqlParameter("@AnhHoaDon", SqlDbType.NVarChar, 255) { Value = string.IsNullOrWhiteSpace(anhHoaDon) ? (object)DBNull.Value : anhHoaDon.Trim() }
            };

            return ExecuteNonQuery(query, parameters) > 0;
        }

        // 5. Cập nhật giao dịch
        public bool SuaGiaoDich(int maGiaoDich, int maVi, int maDanhMuc, decimal soTien, DateTime ngayThucHien, string hinhThucThanhToan, string ghiChu, string anhHoaDon)
        {
            string query = @"
                UPDATE dbo.GiaoDich
                SET NgayThucHien = @NgayThucHien,
                    MaVi = @MaVi,
                    MaDanhMuc = @MaDanhMuc,
                    SoTien = @SoTien,
                    HinhThucThanhToan = @HinhThucThanhToan,
                    GhiChu = @GhiChu,
                    AnhHoaDon = @AnhHoaDon
                WHERE MaGiaoDich = @MaGiaoDich";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaGiaoDich", SqlDbType.Int) { Value = maGiaoDich },
                new SqlParameter("@NgayThucHien", SqlDbType.DateTime) { Value = ngayThucHien },
                new SqlParameter("@MaVi", SqlDbType.Int) { Value = maVi },
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc },
                new SqlParameter("@SoTien", SqlDbType.Decimal) { Precision = 15, Scale = 2, Value = soTien },
                new SqlParameter("@HinhThucThanhToan", SqlDbType.NVarChar, 50) { Value = string.IsNullOrWhiteSpace(hinhThucThanhToan) ? (object)DBNull.Value : hinhThucThanhToan.Trim() },
                new SqlParameter("@GhiChu", SqlDbType.NVarChar, -1) { Value = string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu.Trim() },
                new SqlParameter("@AnhHoaDon", SqlDbType.NVarChar, 255) { Value = string.IsNullOrWhiteSpace(anhHoaDon) ? (object)DBNull.Value : anhHoaDon.Trim() }
            };

            return ExecuteNonQuery(query, parameters) > 0;
        }

        // 6. Xóa giao dịch
        public bool XoaGiaoDich(int maGiaoDich)
        {
            string query = "DELETE FROM dbo.GiaoDich WHERE MaGiaoDich = @MaGiaoDich";
            SqlParameter param = new SqlParameter("@MaGiaoDich", SqlDbType.Int) { Value = maGiaoDich };
            return ExecuteNonQuery(query, param) > 0;
        }

        private DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        private int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}