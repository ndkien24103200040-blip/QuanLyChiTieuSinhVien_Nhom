namespace QuanLyChiTieuSinhVien
{
    partial class FormMain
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
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblClock = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnHanMuc = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnGiaoDich = new System.Windows.Forms.Button();
            this.btnViTien = new System.Windows.Forms.Button();
            this.btnTrangChu = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlCardSoDu = new System.Windows.Forms.Panel();
            this.pnlCardThu = new System.Windows.Forms.Panel();
            this.pnlCardChi = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTongSoDu = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTongThuThang = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTongChiThang = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvGiaoDichGanDay = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlCardSoDu.SuspendLayout();
            this.pnlCardThu.SuspendLayout();
            this.pnlCardChi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDichGanDay)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.IndianRed;
            this.pnlHeader.Controls.Add(this.lblClock);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1184, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblClock
            // 
            this.lblClock.AutoSize = true;
            this.lblClock.Location = new System.Drawing.Point(692, 21);
            this.lblClock.Name = "lblClock";
            this.lblClock.Size = new System.Drawing.Size(33, 13);
            this.lblClock.TabIndex = 1;
            this.lblClock.Text = "TIME";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTitle.Location = new System.Drawing.Point(158, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(299, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ CHI TIÊU SINH VIÊN";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.IndianRed;
            this.pnlSidebar.Controls.Add(this.btnDangXuat);
            this.pnlSidebar.Controls.Add(this.btnHanMuc);
            this.pnlSidebar.Controls.Add(this.btnThongKe);
            this.pnlSidebar.Controls.Add(this.btnGiaoDich);
            this.pnlSidebar.Controls.Add(this.btnViTien);
            this.pnlSidebar.Controls.Add(this.btnTrangChu);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 60);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 601);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Location = new System.Drawing.Point(34, 308);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(152, 23);
            this.btnDangXuat.TabIndex = 5;
            this.btnDangXuat.Text = "🚪 Thoát";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnHanMuc
            // 
            this.btnHanMuc.Location = new System.Drawing.Point(34, 256);
            this.btnHanMuc.Name = "btnHanMuc";
            this.btnHanMuc.Size = new System.Drawing.Size(152, 23);
            this.btnHanMuc.TabIndex = 4;
            this.btnHanMuc.Text = "🎯 Hạn mức Ngân sách";
            this.btnHanMuc.UseVisualStyleBackColor = true;
            this.btnHanMuc.Click += new System.EventHandler(this.btnHanMuc_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(34, 208);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(152, 23);
            this.btnThongKe.TabIndex = 3;
            this.btnThongKe.Text = "📊 Báo cáo / Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnGiaoDich
            // 
            this.btnGiaoDich.Location = new System.Drawing.Point(34, 153);
            this.btnGiaoDich.Name = "btnGiaoDich";
            this.btnGiaoDich.Size = new System.Drawing.Size(152, 23);
            this.btnGiaoDich.TabIndex = 2;
            this.btnGiaoDich.Text = "🛒 Giao dịch Thu/Chi";
            this.btnGiaoDich.UseVisualStyleBackColor = true;
            this.btnGiaoDich.Click += new System.EventHandler(this.btnGiaoDich_Click);
            // 
            // btnViTien
            // 
            this.btnViTien.Location = new System.Drawing.Point(34, 98);
            this.btnViTien.Name = "btnViTien";
            this.btnViTien.Size = new System.Drawing.Size(152, 23);
            this.btnViTien.TabIndex = 1;
            this.btnViTien.Text = "💳 Quản lý Ví tiền";
            this.btnViTien.UseVisualStyleBackColor = true;
            this.btnViTien.Click += new System.EventHandler(this.btnViTien_Click);
            // 
            // btnTrangChu
            // 
            this.btnTrangChu.Location = new System.Drawing.Point(34, 43);
            this.btnTrangChu.Name = "btnTrangChu";
            this.btnTrangChu.Size = new System.Drawing.Size(152, 23);
            this.btnTrangChu.TabIndex = 0;
            this.btnTrangChu.Text = "🏠 Trang chủ";
            this.btnTrangChu.UseVisualStyleBackColor = true;
            this.btnTrangChu.Click += new System.EventHandler(this.btnTrangChu_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.Bisque;
            this.pnlContent.Controls.Add(this.dgvGiaoDichGanDay);
            this.pnlContent.Controls.Add(this.label4);
            this.pnlContent.Controls.Add(this.pnlCardChi);
            this.pnlContent.Controls.Add(this.pnlCardThu);
            this.pnlContent.Controls.Add(this.pnlCardSoDu);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(220, 60);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(964, 601);
            this.pnlContent.TabIndex = 2;
            // 
            // pnlCardSoDu
            // 
            this.pnlCardSoDu.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.pnlCardSoDu.Controls.Add(this.lblTongSoDu);
            this.pnlCardSoDu.Controls.Add(this.label1);
            this.pnlCardSoDu.Location = new System.Drawing.Point(0, 0);
            this.pnlCardSoDu.Name = "pnlCardSoDu";
            this.pnlCardSoDu.Size = new System.Drawing.Size(854, 32);
            this.pnlCardSoDu.TabIndex = 0;
            // 
            // pnlCardThu
            // 
            this.pnlCardThu.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.pnlCardThu.Controls.Add(this.lblTongThuThang);
            this.pnlCardThu.Controls.Add(this.label2);
            this.pnlCardThu.Location = new System.Drawing.Point(0, 31);
            this.pnlCardThu.Name = "pnlCardThu";
            this.pnlCardThu.Size = new System.Drawing.Size(854, 35);
            this.pnlCardThu.TabIndex = 1;
            // 
            // pnlCardChi
            // 
            this.pnlCardChi.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.pnlCardChi.Controls.Add(this.lblTongChiThang);
            this.pnlCardChi.Controls.Add(this.label3);
            this.pnlCardChi.Location = new System.Drawing.Point(0, 65);
            this.pnlCardChi.Name = "pnlCardChi";
            this.pnlCardChi.Size = new System.Drawing.Size(860, 33);
            this.pnlCardChi.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(64, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(200, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "TỔNG SỐ DƯ HIỆN TẠI";
            // 
            // lblTongSoDu
            // 
            this.lblTongSoDu.AutoSize = true;
            this.lblTongSoDu.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSoDu.Location = new System.Drawing.Point(333, 4);
            this.lblTongSoDu.Name = "lblTongSoDu";
            this.lblTongSoDu.Size = new System.Drawing.Size(70, 24);
            this.lblTongSoDu.TabIndex = 1;
            this.lblTongSoDu.Text = "0 VNĐ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(64, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(206, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "TỔNG THU THÁNG NÀY";
            // 
            // lblTongThuThang
            // 
            this.lblTongThuThang.AutoSize = true;
            this.lblTongThuThang.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongThuThang.Location = new System.Drawing.Point(333, 4);
            this.lblTongThuThang.Name = "lblTongThuThang";
            this.lblTongThuThang.Size = new System.Drawing.Size(70, 24);
            this.lblTongThuThang.TabIndex = 1;
            this.lblTongThuThang.Text = "0 VNĐ";
            this.lblTongThuThang.Click += new System.EventHandler(this.lblTongThuThang_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(64, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(201, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "TỔNG CHI THÁNG NÀY";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblTongChiThang
            // 
            this.lblTongChiThang.AutoSize = true;
            this.lblTongChiThang.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongChiThang.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTongChiThang.Location = new System.Drawing.Point(333, 3);
            this.lblTongChiThang.Name = "lblTongChiThang";
            this.lblTongChiThang.Size = new System.Drawing.Size(70, 24);
            this.lblTongChiThang.TabIndex = 1;
            this.lblTongChiThang.Text = "0 VNĐ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(312, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(193, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "GIAO DỊCH MỚI NHẤT";
            // 
            // dgvGiaoDichGanDay
            // 
            this.dgvGiaoDichGanDay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGiaoDichGanDay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGiaoDichGanDay.Location = new System.Drawing.Point(72, 179);
            this.dgvGiaoDichGanDay.Name = "dgvGiaoDichGanDay";
            this.dgvGiaoDichGanDay.Size = new System.Drawing.Size(711, 205);
            this.dgvGiaoDichGanDay.TabIndex = 4;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormMain";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlCardSoDu.ResumeLayout(false);
            this.pnlCardSoDu.PerformLayout();
            this.pnlCardThu.ResumeLayout(false);
            this.pnlCardThu.PerformLayout();
            this.pnlCardChi.ResumeLayout(false);
            this.pnlCardChi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDichGanDay)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnHanMuc;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnGiaoDich;
        private System.Windows.Forms.Button btnViTien;
        private System.Windows.Forms.Button btnTrangChu;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlCardThu;
        private System.Windows.Forms.Panel pnlCardChi;
        private System.Windows.Forms.Panel pnlCardSoDu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTongSoDu;
        private System.Windows.Forms.Label lblTongThuThang;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTongChiThang;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvGiaoDichGanDay;
        private System.Windows.Forms.Label label4;
    }
}