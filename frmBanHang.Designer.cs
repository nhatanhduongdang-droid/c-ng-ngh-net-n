namespace TAPHOA
{
    partial class frmBanHang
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
            this.grpSanPham = new System.Windows.Forms.GroupBox();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.btnThemVaoGio = new System.Windows.Forms.Button();
            this.txtTimSP = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.grpGio = new System.Windows.Forms.GroupBox();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.grpThanhToan = new System.Windows.Forms.GroupBox();
            this.btnLichSu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.lblTienThua = new System.Windows.Forms.Label();
            this.lblThanhToan = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.txtTienKhach = new System.Windows.Forms.TextBox();
            this.txtGiamGia = new System.Windows.Forms.TextBox();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.lblTienKhach = new System.Windows.Forms.Label();
            this.lblGiamGia = new System.Windows.Forms.Label();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtTenKhach = new System.Windows.Forms.TextBox();
            this.lblTenKhach = new System.Windows.Forms.Label();
            this.grpSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.grpGio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.grpThanhToan.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpSanPham
            // 
            this.grpSanPham.Controls.Add(this.dgvSanPham);
            this.grpSanPham.Controls.Add(this.btnThemVaoGio);
            this.grpSanPham.Controls.Add(this.txtTimSP);
            this.grpSanPham.Location = new System.Drawing.Point(8, 58);
            this.grpSanPham.Name = "grpSanPham";
            this.grpSanPham.Size = new System.Drawing.Size(370, 640);
            this.grpSanPham.TabIndex = 0;
            this.grpSanPham.TabStop = false;
            this.grpSanPham.Text = "Danh mục sản phẩm";
            // 
            // dgvSanPham
            // 
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPham.Location = new System.Drawing.Point(8, 89);
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.RowHeadersWidth = 62;
            this.dgvSanPham.RowTemplate.Height = 28;
            this.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.Size = new System.Drawing.Size(348, 545);
            this.dgvSanPham.TabIndex = 2;
            this.dgvSanPham.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSanPham_CellContentClick);
            // 
            // btnThemVaoGio
            // 
            this.btnThemVaoGio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(80)))));
            this.btnThemVaoGio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemVaoGio.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.btnThemVaoGio.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnThemVaoGio.Location = new System.Drawing.Point(278, 47);
            this.btnThemVaoGio.Name = "btnThemVaoGio";
            this.btnThemVaoGio.Size = new System.Drawing.Size(78, 36);
            this.btnThemVaoGio.TabIndex = 1;
            this.btnThemVaoGio.Text = "+ Thêm";
            this.btnThemVaoGio.UseVisualStyleBackColor = false;
            // 
            // txtTimSP
            // 
            this.txtTimSP.Location = new System.Drawing.Point(8, 52);
            this.txtTimSP.Name = "txtTimSP";
            this.txtTimSP.Size = new System.Drawing.Size(260, 26);
            this.txtTimSP.TabIndex = 0;
            this.txtTimSP.Text = "\r\n";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // grpGio
            // 
            this.grpGio.Controls.Add(this.dgvCart);
            this.grpGio.Location = new System.Drawing.Point(386, 58);
            this.grpGio.Name = "grpGio";
            this.grpGio.Size = new System.Drawing.Size(620, 640);
            this.grpGio.TabIndex = 2;
            this.grpGio.TabStop = false;
            this.grpGio.Text = "🛒 Giỏ hàng";
            this.grpGio.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // dgvCart
            // 
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCart.Location = new System.Drawing.Point(6, 34);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.RowHeadersWidth = 62;
            this.dgvCart.RowTemplate.Height = 28;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(602, 606);
            this.dgvCart.TabIndex = 0;
            // 
            // grpThanhToan
            // 
            this.grpThanhToan.Controls.Add(this.btnLichSu);
            this.grpThanhToan.Controls.Add(this.btnHuy);
            this.grpThanhToan.Controls.Add(this.btnThanhToan);
            this.grpThanhToan.Controls.Add(this.lblTienThua);
            this.grpThanhToan.Controls.Add(this.lblThanhToan);
            this.grpThanhToan.Controls.Add(this.lblTongTien);
            this.grpThanhToan.Controls.Add(this.txtGhiChu);
            this.grpThanhToan.Controls.Add(this.txtTienKhach);
            this.grpThanhToan.Controls.Add(this.txtGiamGia);
            this.grpThanhToan.Controls.Add(this.txtSDT);
            this.grpThanhToan.Controls.Add(this.lblGhiChu);
            this.grpThanhToan.Controls.Add(this.lblTienKhach);
            this.grpThanhToan.Controls.Add(this.lblGiamGia);
            this.grpThanhToan.Controls.Add(this.lblSDT);
            this.grpThanhToan.Controls.Add(this.txtTenKhach);
            this.grpThanhToan.Controls.Add(this.lblTenKhach);
            this.grpThanhToan.Location = new System.Drawing.Point(1014, 58);
            this.grpThanhToan.Name = "grpThanhToan";
            this.grpThanhToan.Size = new System.Drawing.Size(248, 640);
            this.grpThanhToan.TabIndex = 3;
            this.grpThanhToan.TabStop = false;
            this.grpThanhToan.Text = "💰 Thanh toán";
            this.grpThanhToan.Enter += new System.EventHandler(this.grpThanhToan_Enter);
            // 
            // btnLichSu
            // 
            this.btnLichSu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(120)))), ((int)(((byte)(200)))));
            this.btnLichSu.ForeColor = System.Drawing.Color.Black;
            this.btnLichSu.Location = new System.Drawing.Point(6, 544);
            this.btnLichSu.Name = "btnLichSu";
            this.btnLichSu.Size = new System.Drawing.Size(174, 30);
            this.btnLichSu.TabIndex = 15;
            this.btnLichSu.Text = "📋 Lịch sử";
            this.btnLichSu.UseVisualStyleBackColor = false;
            this.btnLichSu.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnHuy.Location = new System.Drawing.Point(6, 497);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(174, 30);
            this.btnHuy.TabIndex = 14;
            this.btnHuy.Text = "❌ HỦY HÓA ĐƠN";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(80)))));
            this.btnThanhToan.Location = new System.Drawing.Point(6, 450);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(174, 30);
            this.btnThanhToan.TabIndex = 13;
            this.btnThanhToan.Text = "✅ THANH TOÁN";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            // 
            // lblTienThua
            // 
            this.lblTienThua.AutoSize = true;
            this.lblTienThua.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTienThua.Location = new System.Drawing.Point(6, 408);
            this.lblTienThua.Name = "lblTienThua";
            this.lblTienThua.Size = new System.Drawing.Size(105, 20);
            this.lblTienThua.TabIndex = 12;
            this.lblTienThua.Text = "Tiền thừa: 0 đ";
            this.lblTienThua.Click += new System.EventHandler(this.lblTienThua_Click);
            // 
            // lblThanhToan
            // 
            this.lblThanhToan.AutoSize = true;
            this.lblThanhToan.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblThanhToan.Location = new System.Drawing.Point(6, 374);
            this.lblThanhToan.Name = "lblThanhToan";
            this.lblThanhToan.Size = new System.Drawing.Size(120, 20);
            this.lblThanhToan.TabIndex = 11;
            this.lblThanhToan.Text = "Thanh toán: 0 đ";
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(80)))), ((int)(((byte)(160)))));
            this.lblTongTien.Location = new System.Drawing.Point(6, 338);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(105, 20);
            this.lblTongTien.TabIndex = 10;
            this.lblTongTien.Text = "Tổng tiền: 0 đ";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(80, 276);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(100, 26);
            this.txtGhiChu.TabIndex = 9;
            // 
            // txtTienKhach
            // 
            this.txtTienKhach.Location = new System.Drawing.Point(133, 220);
            this.txtTienKhach.Name = "txtTienKhach";
            this.txtTienKhach.Size = new System.Drawing.Size(100, 26);
            this.txtTienKhach.TabIndex = 8;
            // 
            // txtGiamGia
            // 
            this.txtGiamGia.Location = new System.Drawing.Point(111, 164);
            this.txtGiamGia.Name = "txtGiamGia";
            this.txtGiamGia.Size = new System.Drawing.Size(100, 26);
            this.txtGiamGia.TabIndex = 7;
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(118, 108);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(100, 26);
            this.txtSDT.TabIndex = 6;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(6, 276);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(68, 20);
            this.lblGhiChu.TabIndex = 5;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // lblTienKhach
            // 
            this.lblTienKhach.AutoSize = true;
            this.lblTienKhach.Location = new System.Drawing.Point(6, 220);
            this.lblTienKhach.Name = "lblTienKhach";
            this.lblTienKhach.Size = new System.Drawing.Size(121, 20);
            this.lblTienKhach.TabIndex = 4;
            this.lblTienKhach.Text = "Tiền khách đưa:";
            // 
            // lblGiamGia
            // 
            this.lblGiamGia.AutoSize = true;
            this.lblGiamGia.Location = new System.Drawing.Point(6, 164);
            this.lblGiamGia.Name = "lblGiamGia";
            this.lblGiamGia.Size = new System.Drawing.Size(99, 20);
            this.lblGiamGia.TabIndex = 3;
            this.lblGiamGia.Text = "Giảm giá (đ):";
            this.lblGiamGia.Click += new System.EventHandler(this.txtGiamGia_Click);
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(6, 108);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(106, 20);
            this.lblSDT.TabIndex = 2;
            this.lblSDT.Text = "Số điện thoại:";
            // 
            // txtTenKhach
            // 
            this.txtTenKhach.Location = new System.Drawing.Point(99, 52);
            this.txtTenKhach.Name = "txtTenKhach";
            this.txtTenKhach.Size = new System.Drawing.Size(100, 26);
            this.txtTenKhach.TabIndex = 1;
            // 
            // lblTenKhach
            // 
            this.lblTenKhach.AutoSize = true;
            this.lblTenKhach.Location = new System.Drawing.Point(6, 52);
            this.lblTenKhach.Name = "lblTenKhach";
            this.lblTenKhach.Size = new System.Drawing.Size(87, 20);
            this.lblTenKhach.TabIndex = 0;
            this.lblTenKhach.Text = "Tên khách:";
            // 
            // frmBanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1258, 704);
            this.Controls.Add(this.grpThanhToan);
            this.Controls.Add(this.grpGio);
            this.Controls.Add(this.grpSanPham);
            this.Name = "frmBanHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🏪 Cửa Hàng Tạp Hóa";
            this.Load += new System.EventHandler(this.frmBanHang_Load);
            this.Click += new System.EventHandler(this.frmBanHang_Click);
            this.grpSanPham.ResumeLayout(false);
            this.grpSanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.grpGio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.grpThanhToan.ResumeLayout(false);
            this.grpThanhToan.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpSanPham;
        private System.Windows.Forms.TextBox txtTimSP;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Button btnThemVaoGio;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.GroupBox grpGio;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.GroupBox grpThanhToan;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.Label lblTienKhach;
        private System.Windows.Forms.Label lblGiamGia;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtTenKhach;
        private System.Windows.Forms.Label lblTenKhach;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.TextBox txtTienKhach;
        private System.Windows.Forms.TextBox txtGiamGia;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblTienThua;
        private System.Windows.Forms.Label lblThanhToan;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnLichSu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnThanhToan;
    }
}

