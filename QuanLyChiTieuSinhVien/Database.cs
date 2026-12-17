using System;
using System.Data;
using System.Data.SqlClient; // Thư viện mặc định của C# dành cho SQL Server

namespace QuanLyChiTieuSinhVien
{
    public class Database
    {
        // Chuỗi kết nối lấy ĐÚNG tên Server và Database trong ảnh của bạn
        private static string connString = @"Data Source=DESKTOP-H6JJL7K\MSSQLSERVER02;Initial Catalog=QuanLyChiTieu;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connString);
        }

        // 1. Hàm lấy dữ liệu (SELECT)
        public static DataTable GetData(string query)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi kết nối SQL Server: " + ex.Message);
                }
            }
        }

        // 2. Hàm Thêm / Sửa / Xóa (INSERT, UPDATE, DELETE)
        public static bool ExecuteQuery(string query)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi thực thi SQL: " + ex.Message);
                }
            }
        }
    }
}