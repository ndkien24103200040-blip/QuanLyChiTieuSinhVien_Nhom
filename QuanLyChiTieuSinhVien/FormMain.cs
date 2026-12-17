using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyChiTieuSinhVien
{
    public partial class FormMain : Form
    {
        private Form activeForm = null;

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            // Mặc định tự động mở màn hình Ví tiền khi mới khởi động ứng dụng
            LoadDashboardData();
        }

        // Hàm nhúng Form con trực tiếp vào Panel pnlContent ở giữa
        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        // --- BỘ SỰ KIỆN CLICK MENU SIDEBAR (ĐÃ DỌN SẠCH CÁC HÀM TRÙNG) ---

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            // 1. Tắt Form con (nếu đang mở đè lên) để lộ lại Panel 3
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm = null;
            }
            // 2. Cập nhật số liệu mới nhất lên Panel 3
            LoadDashboardData();
        }

        private void btnViTien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Form1()); // Mở màn hình Quản lý Ví tiền (Form1)
        }

        private void btnGiaoDich_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormGiaoDich()); // Mở màn hình Giao dịch Thu/Chi
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormThongKe()); // Mở màn hình Báo cáo Thống kê
        }

        private void btnHanMuc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormHanMuc()); // Mở màn hình Cài đặt Hạn mức
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit(); // Đóng ứng dụng
            }
        }

        // Đồng hồ chạy thời gian thực ở góc trên Header
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void lblTongThuThang_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        // --- BỔ SUNG HÀM NÀY VÀO BÊN TRONG CLASS FormMain ---
        private void LoadDashboardData()
        {
            try
            {
                // 1. Tính tổng số dư các ví
                string sqlSoDu = "SELECT SUM(SoDuHienTai) FROM ViTien";
                DataTable dtSoDu = Database.GetData(sqlSoDu);
                if (dtSoDu.Rows.Count > 0 && dtSoDu.Rows[0][0] != DBNull.Value)
                    lblTongSoDu.Text = Convert.ToDecimal(dtSoDu.Rows[0][0]).ToString("N0") + " VNĐ";

                // 2. Tính tổng Thu tháng này
                string sqlThu = @"SELECT SUM(g.SoTien) FROM GiaoDich g 
                          JOIN DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc 
                          WHERE (d.LoaiDanhMuc LIKE N'%Thu%') 
                            AND MONTH(g.NgayThucHien) = MONTH(CURRENT_DATE()) 
                            AND YEAR(g.NgayThucHien) = YEAR(CURRENT_DATE())";
                DataTable dtThu = Database.GetData(sqlThu);
                if (dtThu.Rows.Count > 0 && dtThu.Rows[0][0] != DBNull.Value)
                    lblTongThuThang.Text = Convert.ToDecimal(dtThu.Rows[0][0]).ToString("N0") + " VNĐ";

                // 3. Tính tổng Chi tháng này
                string sqlChi = @"SELECT SUM(g.SoTien) FROM GiaoDich g 
                          JOIN DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc 
                          WHERE (d.LoaiDanhMuc LIKE N'%Chi%') 
                            AND MONTH(g.NgayThucHien) = MONTH(CURRENT_DATE()) 
                            AND YEAR(g.NgayThucHien) = YEAR(CURRENT_DATE())";
                DataTable dtChi = Database.GetData(sqlChi);
                if (dtChi.Rows.Count > 0 && dtChi.Rows[0][0] != DBNull.Value)
                    lblTongChiThang.Text = Convert.ToDecimal(dtChi.Rows[0][0]).ToString("N0") + " VNĐ";

                // 4. Lấy 5 giao dịch gần nhất nạp lên bảng ở Panel 3
                string sqlRecent = @"SELECT g.MaGiaoDich AS [Mã GD], g.NgayThucHien AS [Ngày], 
                                    v.TenVi AS [Ví], d.TenDanhMuc AS [Danh Mục], 
                                    g.SoTien AS [Số Tiền], g.GhiChu AS [Ghi Chú]
                             FROM GiaoDich g 
                             LEFT JOIN ViTien v ON g.MaVi = v.MaVi 
                             LEFT JOIN DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc 
                             ORDER BY g.NgayThucHien DESC LIMIT 5";
                dgvGiaoDichGanDay.DataSource = Database.GetData(sqlRecent);
            }
            catch { }
        }
    }
}