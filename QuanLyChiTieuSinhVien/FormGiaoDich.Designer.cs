
namespace QuanLyChiTieuSinhVien
{
    partial class FormGiaoDich
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpNhapLieu = new System.Windows.Forms.GroupBox();
            this.cboHinhThucTT = new System.Windows.Forms.ComboBox();
            this.lblHinhThucTT = new System.Windows.Forms.Label();
            this.btnXoaAnh = new System.Windows.Forms.Button();
            this.btnChonAnh = new System.Windows.Forms.Button();
            this.picHoaDon = new System.Windows.Forms.PictureBox();
            this.lblAnh = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.dtpNgayGD = new System.Windows.Forms.DateTimePicker();
            this.lblNgay = new System.Windows.Forms.Label();
            this.txtSoTien = new System.Windows.Forms.TextBox();
            this.lblSoTien = new System.Windows.Forms.Label();
            this.cboDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblDanhMuc = new System.Windows.Forms.Label();
            this.cboVi = new System.Windows.Forms.ComboBox();
            this.lblVi = new System.Windows.Forms.Label();
            this.radChi = new System.Windows.Forms.RadioButton();
            this.radThu = new System.Windows.Forms.RadioButton();
            this.lblLoaiGD = new System.Windows.Forms.Label();
            this.grpBoLoc = new System.Windows.Forms.GroupBox();
            this.btnBoLoc = new System.Windows.Forms.Button();
            this.btnLoc = new System.Windows.Forms.Button();
            this.cboLocDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblLocDanhMuc = new System.Windows.Forms.Label();
            this.cboLocVi = new System.Windows.Forms.ComboBox();
            this.lblLocVi = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.chkLocNgay = new System.Windows.Forms.CheckBox();
            this.dgvGiaoDich = new System.Windows.Forms.DataGridView();
            this.lblTongKet = new System.Windows.Forms.Label();
            this.grpNhapLieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHoaDon)).BeginInit();
            this.grpBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDich)).BeginInit();
            this.SuspendLayout();

            // grpNhapLieu
            this.grpNhapLieu.Controls.Add(this.cboHinhThucTT);
            this.grpNhapLieu.Controls.Add(this.lblHinhThucTT);
            this.grpNhapLieu.Controls.Add(this.btnXoaAnh);
            this.grpNhapLieu.Controls.Add(this.btnChonAnh);
            this.grpNhapLieu.Controls.Add(this.picHoaDon);
            this.grpNhapLieu.Controls.Add(this.lblAnh);
            this.grpNhapLieu.Controls.Add(this.btnLamMoi);
            this.grpNhapLieu.Controls.Add(this.btnXoa);
            this.grpNhapLieu.Controls.Add(this.btnSua);
            this.grpNhapLieu.Controls.Add(this.btnThem);
            this.grpNhapLieu.Controls.Add(this.txtGhiChu);
            this.grpNhapLieu.Controls.Add(this.lblGhiChu);
            this.grpNhapLieu.Controls.Add(this.dtpNgayGD);
            this.grpNhapLieu.Controls.Add(this.lblNgay);
            this.grpNhapLieu.Controls.Add(this.txtSoTien);
            this.grpNhapLieu.Controls.Add(this.lblSoTien);
            this.grpNhapLieu.Controls.Add(this.cboDanhMuc);
            this.grpNhapLieu.Controls.Add(this.lblDanhMuc);
            this.grpNhapLieu.Controls.Add(this.cboVi);
            this.grpNhapLieu.Controls.Add(this.lblVi);
            this.grpNhapLieu.Controls.Add(this.radChi);
            this.grpNhapLieu.Controls.Add(this.radThu);
            this.grpNhapLieu.Controls.Add(this.lblLoaiGD);
            this.grpNhapLieu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpNhapLieu.Location = new System.Drawing.Point(12, 12);
            this.grpNhapLieu.Name = "grpNhapLieu";
            this.grpNhapLieu.Size = new System.Drawing.Size(365, 616);
            this.grpNhapLieu.TabIndex = 0;
            this.grpNhapLieu.TabStop = false;
            this.grpNhapLieu.Text = "THÔNG TIN GIAO DỊCH THU / CHI";

            // lblLoaiGD & RadioButtons
            this.lblLoaiGD.AutoSize = true;
            this.lblLoaiGD.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblLoaiGD.Location = new System.Drawing.Point(15, 30);
            this.lblLoaiGD.Name = "lblLoaiGD";
            this.lblLoaiGD.Text = "Loại giao dịch:";

            this.radThu.AutoSize = true;
            this.radThu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.radThu.ForeColor = System.Drawing.Color.SeaGreen;
            this.radThu.Location = new System.Drawing.Point(132, 28);
            this.radThu.Name = "radThu";
            this.radThu.Text = "Thu nhập";
            this.radThu.CheckedChanged += new System.EventHandler(this.radLoaiGD_CheckedChanged);

            this.radChi.AutoSize = true;
            this.radChi.Checked = true;
            this.radChi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.radChi.ForeColor = System.Drawing.Color.Crimson;
            this.radChi.Location = new System.Drawing.Point(235, 28);
            this.radChi.Name = "radChi";
            this.radChi.Text = "Chi tiêu";
            this.radChi.CheckedChanged += new System.EventHandler(this.radLoaiGD_CheckedChanged);

            // lblVi & cboVi
            this.lblVi.AutoSize = true;
            this.lblVi.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblVi.Location = new System.Drawing.Point(15, 64);
            this.lblVi.Name = "lblVi";
            this.lblVi.Text = "Ví tiền:";

            this.cboVi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVi.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboVi.Location = new System.Drawing.Point(132, 61);
            this.cboVi.Name = "cboVi";
            this.cboVi.Size = new System.Drawing.Size(215, 25);

            // lblDanhMuc & cboDanhMuc
            this.lblDanhMuc.AutoSize = true;
            this.lblDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblDanhMuc.Location = new System.Drawing.Point(15, 98);
            this.lblDanhMuc.Name = "lblDanhMuc";
            this.lblDanhMuc.Text = "Danh mục:";

            this.cboDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboDanhMuc.Location = new System.Drawing.Point(132, 95);
            this.cboDanhMuc.Name = "cboDanhMuc";
            this.cboDanhMuc.Size = new System.Drawing.Size(215, 25);

            // lblSoTien & txtSoTien
            this.lblSoTien.AutoSize = true;
            this.lblSoTien.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSoTien.Location = new System.Drawing.Point(15, 132);
            this.lblSoTien.Name = "lblSoTien";
            this.lblSoTien.Text = "Số tiền (VNĐ):";

            this.txtSoTien.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtSoTien.Location = new System.Drawing.Point(132, 129);
            this.txtSoTien.Name = "txtSoTien";
            this.txtSoTien.Size = new System.Drawing.Size(215, 25);

            // lblHinhThucTT & cboHinhThucTT
            this.lblHinhThucTT.AutoSize = true;
            this.lblHinhThucTT.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblHinhThucTT.Location = new System.Drawing.Point(15, 166);
            this.lblHinhThucTT.Name = "lblHinhThucTT";
            this.lblHinhThucTT.Text = "Hình thức TT:";

            this.cboHinhThucTT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboHinhThucTT.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboHinhThucTT.Items.AddRange(new object[] {
                "Tiền mặt",
                "Chuyển khoản",
                "Ví điện tử",
                "Quẹt thẻ"});
            this.cboHinhThucTT.Location = new System.Drawing.Point(132, 163);
            this.cboHinhThucTT.Name = "cboHinhThucTT";
            this.cboHinhThucTT.Size = new System.Drawing.Size(215, 25);

            // lblNgay & dtpNgayGD
            this.lblNgay.AutoSize = true;
            this.lblNgay.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblNgay.Location = new System.Drawing.Point(15, 200);
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.Text = "Ngày thực hiện:";

            this.dtpNgayGD.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgayGD.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpNgayGD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayGD.Location = new System.Drawing.Point(132, 197);
            this.dtpNgayGD.Name = "dtpNgayGD";
            this.dtpNgayGD.Size = new System.Drawing.Size(215, 25);

            // lblGhiChu & txtGhiChu
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblGhiChu.Location = new System.Drawing.Point(15, 234);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Text = "Ghi chú:";

            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtGhiChu.Location = new System.Drawing.Point(132, 231);
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(215, 52);

            // Ảnh hóa đơn
            this.lblAnh.AutoSize = true;
            this.lblAnh.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblAnh.Location = new System.Drawing.Point(15, 297);
            this.lblAnh.Name = "lblAnh";
            this.lblAnh.Text = "Ảnh hóa đơn:";

            this.btnChonAnh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnChonAnh.Location = new System.Drawing.Point(132, 293);
            this.btnChonAnh.Name = "btnChonAnh";
            this.btnChonAnh.Size = new System.Drawing.Size(112, 28);
            this.btnChonAnh.Text = "Chọn ảnh...";
            this.btnChonAnh.Click += new System.EventHandler(this.btnChonAnh_Click);

            this.btnXoaAnh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnXoaAnh.Location = new System.Drawing.Point(250, 293);
            this.btnXoaAnh.Name = "btnXoaAnh";
            this.btnXoaAnh.Size = new System.Drawing.Size(97, 28);
            this.btnXoaAnh.Text = "Bỏ ảnh";
            this.btnXoaAnh.Click += new System.EventHandler(this.btnXoaAnh_Click);

            this.picHoaDon.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picHoaDon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picHoaDon.Location = new System.Drawing.Point(132, 327);
            this.picHoaDon.Name = "picHoaDon";
            this.picHoaDon.Size = new System.Drawing.Size(215, 175);
            this.picHoaDon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHoaDon.TabStop = false;

            // Các nút thao tác
            this.btnThem.BackColor = System.Drawing.Color.SeaGreen;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(18, 516);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(158, 38);
            this.btnThem.Text = "Lưu Giao Dịch";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(189, 516);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(158, 38);
            this.btnSua.Text = "Cập Nhật";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.BackColor = System.Drawing.Color.Crimson;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(18, 562);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(158, 38);
            this.btnXoa.Text = "Xóa Giao Dịch";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Location = new System.Drawing.Point(189, 562);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(158, 38);
            this.btnLamMoi.Text = "Làm Mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            // grpBoLoc
            this.grpBoLoc.Controls.Add(this.btnBoLoc);
            this.grpBoLoc.Controls.Add(this.btnLoc);
            this.grpBoLoc.Controls.Add(this.cboLocDanhMuc);
            this.grpBoLoc.Controls.Add(this.lblLocDanhMuc);
            this.grpBoLoc.Controls.Add(this.cboLocVi);
            this.grpBoLoc.Controls.Add(this.lblLocVi);
            this.grpBoLoc.Controls.Add(this.dtpDenNgay);
            this.grpBoLoc.Controls.Add(this.lblDenNgay);
            this.grpBoLoc.Controls.Add(this.dtpTuNgay);
            this.grpBoLoc.Controls.Add(this.chkLocNgay);
            this.grpBoLoc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpBoLoc.Location = new System.Drawing.Point(390, 12);
            this.grpBoLoc.Name = "grpBoLoc";
            this.grpBoLoc.Size = new System.Drawing.Size(780, 95);
            this.grpBoLoc.TabIndex = 1;
            this.grpBoLoc.TabStop = false;
            this.grpBoLoc.Text = "TRA CỨU & LỌC NHẬT KÝ GIAO DỊCH";

            this.chkLocNgay.AutoSize = true;
            this.chkLocNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkLocNgay.Location = new System.Drawing.Point(15, 28);
            this.chkLocNgay.Name = "chkLocNgay";
            this.chkLocNgay.Text = "Từ ngày:";

            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(100, 25);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(120, 24);

            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDenNgay.Location = new System.Drawing.Point(230, 28);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Text = "Đến ngày:";

            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(302, 25);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(120, 24);

            this.lblLocVi.AutoSize = true;
            this.lblLocVi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLocVi.Location = new System.Drawing.Point(15, 62);
            this.lblLocVi.Name = "lblLocVi";
            this.lblLocVi.Text = "Ví tiền:";

            this.cboLocVi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocVi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboLocVi.Location = new System.Drawing.Point(100, 58);
            this.cboLocVi.Name = "cboLocVi";
            this.cboLocVi.Size = new System.Drawing.Size(170, 24);

            this.lblLocDanhMuc.AutoSize = true;
            this.lblLocDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLocDanhMuc.Location = new System.Drawing.Point(285, 62);
            this.lblLocDanhMuc.Name = "lblLocDanhMuc";
            this.lblLocDanhMuc.Text = "Danh mục:";

            this.cboLocDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboLocDanhMuc.Location = new System.Drawing.Point(362, 58);
            this.cboLocDanhMuc.Name = "cboLocDanhMuc";
            this.cboLocDanhMuc.Size = new System.Drawing.Size(185, 24);

            this.btnLoc.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoc.ForeColor = System.Drawing.Color.White;
            this.btnLoc.Location = new System.Drawing.Point(565, 24);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(95, 58);
            this.btnLoc.Text = "Lọc Dữ Liệu";
            this.btnLoc.UseVisualStyleBackColor = false;
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);

            this.btnBoLoc.Location = new System.Drawing.Point(668, 24);
            this.btnBoLoc.Name = "btnBoLoc";
            this.btnBoLoc.Size = new System.Drawing.Size(95, 58);
            this.btnBoLoc.Text = "Hiện Tất Cả";
            this.btnBoLoc.Click += new System.EventHandler(this.btnBoLoc_Click);

            // dgvGiaoDich
            this.dgvGiaoDich.AllowUserToAddRows = false;
            this.dgvGiaoDich.AllowUserToDeleteRows = false;
            this.dgvGiaoDich.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGiaoDich.BackgroundColor = System.Drawing.Color.White;
            this.dgvGiaoDich.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGiaoDich.Location = new System.Drawing.Point(390, 118);
            this.dgvGiaoDich.MultiSelect = false;
            this.dgvGiaoDich.Name = "dgvGiaoDich";
            this.dgvGiaoDich.ReadOnly = true;
            this.dgvGiaoDich.RowHeadersVisible = false;
            this.dgvGiaoDich.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGiaoDich.Size = new System.Drawing.Size(780, 476);
            this.dgvGiaoDich.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGiaoDich_CellClick);
            this.dgvGiaoDich.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvGiaoDich_CellFormatting);

            // lblTongKet
            this.lblTongKet.AutoSize = true;
            this.lblTongKet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTongKet.ForeColor = System.Drawing.Color.Navy;
            this.lblTongKet.Location = new System.Drawing.Point(390, 604);
            this.lblTongKet.Name = "lblTongKet";
            this.lblTongKet.Text = "Tổng Thu: 0 đ   |   Tổng Chi: 0 đ";

            // FormGiaoDich
            this.ClientSize = new System.Drawing.Size(1184, 640);
            this.Controls.Add(this.lblTongKet);
            this.Controls.Add(this.dgvGiaoDich);
            this.Controls.Add(this.grpBoLoc);
            this.Controls.Add(this.grpNhapLieu);
            this.Name = "FormGiaoDich";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Nhật Ký Giao Dịch Thu / Chi";
            this.Load += new System.EventHandler(this.FormGiaoDich_Load);
            this.grpNhapLieu.ResumeLayout(false);
            this.grpNhapLieu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHoaDon)).EndInit();
            this.grpBoLoc.ResumeLayout(false);
            this.grpBoLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDich)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpNhapLieu;
        private System.Windows.Forms.Label lblLoaiGD;
        private System.Windows.Forms.RadioButton radThu;
        private System.Windows.Forms.RadioButton radChi;
        private System.Windows.Forms.Label lblVi;
        private System.Windows.Forms.ComboBox cboVi;
        private System.Windows.Forms.Label lblDanhMuc;
        private System.Windows.Forms.ComboBox cboDanhMuc;
        private System.Windows.Forms.Label lblSoTien;
        private System.Windows.Forms.TextBox txtSoTien;
        private System.Windows.Forms.Label lblHinhThucTT;
        private System.Windows.Forms.ComboBox cboHinhThucTT;
        private System.Windows.Forms.Label lblNgay;
        private System.Windows.Forms.DateTimePicker dtpNgayGD;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblAnh;
        private System.Windows.Forms.Button btnChonAnh;
        private System.Windows.Forms.Button btnXoaAnh;
        private System.Windows.Forms.PictureBox picHoaDon;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grpBoLoc;
        private System.Windows.Forms.CheckBox chkLocNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblLocVi;
        private System.Windows.Forms.ComboBox cboLocVi;
        private System.Windows.Forms.Label lblLocDanhMuc;
        private System.Windows.Forms.ComboBox cboLocDanhMuc;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.Button btnBoLoc;
        private System.Windows.Forms.DataGridView dgvGiaoDich;
        private System.Windows.Forms.Label lblTongKet;
    }
}