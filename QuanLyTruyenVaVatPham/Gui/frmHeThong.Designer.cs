namespace QuanLyTruyenVaVatPham.Gui
{
    partial class frmHeThong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHeThong));
            this.lblTen = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblQuyen = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.từXMLSQLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.từSQLXMLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.trợGiúpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCaoThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.bánHàngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKinhDoanh = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýVậtPhẩmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýTàiKhoảnNhânViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýKhachHangToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLNhanSu = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đổiMậtKhẩuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngNhậpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.chuyểnĐổiDữLiệuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xMLToSQLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sQLToXMLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = true;
            this.lblTen.Location = new System.Drawing.Point(18, 73);
            this.lblTen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(0, 16);
            this.lblTen.TabIndex = 2;
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(77, 52);
            this.lblHoTen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(52, 16);
            this.lblHoTen.TabIndex = 1;
            this.lblHoTen.Text = "Họ Tên";
            // 
            // lblQuyen
            // 
            this.lblQuyen.AutoSize = true;
            this.lblQuyen.Location = new System.Drawing.Point(67, 20);
            this.lblQuyen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQuyen.Name = "lblQuyen";
            this.lblQuyen.Size = new System.Drawing.Size(46, 16);
            this.lblQuyen.TabIndex = 1;
            this.lblQuyen.Text = "Quyền";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Quyền:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblTen);
            this.groupBox1.Controls.Add(this.lblHoTen);
            this.groupBox1.Controls.Add(this.lblQuyen);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(211, 102);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin người dùng";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 52);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Họ Tên:";
            // 
            // từXMLSQLToolStripMenuItem
            // 
            this.từXMLSQLToolStripMenuItem.Name = "từXMLSQLToolStripMenuItem";
            this.từXMLSQLToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.từXMLSQLToolStripMenuItem.Text = "Từ XML-SQL";
            // 
            // từSQLXMLToolStripMenuItem
            // 
            this.từSQLXMLToolStripMenuItem.Name = "từSQLXMLToolStripMenuItem";
            this.từSQLXMLToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.từSQLXMLToolStripMenuItem.Text = "Từ SQL-XML";
            // 
            // trợGiúpToolStripMenuItem
            // 
            this.trợGiúpToolStripMenuItem.Name = "trợGiúpToolStripMenuItem";
            this.trợGiúpToolStripMenuItem.Size = new System.Drawing.Size(78, 24);
            this.trợGiúpToolStripMenuItem.Text = "Trợ giúp";
            // 
            // mnuBaoCaoThongKe
            // 
            this.mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            this.mnuBaoCaoThongKe.Size = new System.Drawing.Size(139, 24);
            this.mnuBaoCaoThongKe.Text = "Quản Lý Hóa Đơn";
            this.mnuBaoCaoThongKe.Click += new System.EventHandler(this.mnuBaoCaoThongKe_Click);
            // 
            // bánHàngToolStripMenuItem
            // 
            this.bánHàngToolStripMenuItem.Name = "bánHàngToolStripMenuItem";
            this.bánHàngToolStripMenuItem.Size = new System.Drawing.Size(211, 26);
            this.bánHàngToolStripMenuItem.Text = "Quản lý Truyện";
            this.bánHàngToolStripMenuItem.Click += new System.EventHandler(this.bánHàngToolStripMenuItem_Click);
            // 
            // mnuKinhDoanh
            // 
            this.mnuKinhDoanh.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bánHàngToolStripMenuItem,
            this.quảnLýVậtPhẩmToolStripMenuItem});
            this.mnuKinhDoanh.Name = "mnuKinhDoanh";
            this.mnuKinhDoanh.Size = new System.Drawing.Size(98, 24);
            this.mnuKinhDoanh.Text = "Kinh doanh";
            // 
            // quảnLýVậtPhẩmToolStripMenuItem
            // 
            this.quảnLýVậtPhẩmToolStripMenuItem.Name = "quảnLýVậtPhẩmToolStripMenuItem";
            this.quảnLýVậtPhẩmToolStripMenuItem.Size = new System.Drawing.Size(211, 26);
            this.quảnLýVậtPhẩmToolStripMenuItem.Text = "Quản Lý Vật Phẩm";
            this.quảnLýVậtPhẩmToolStripMenuItem.Click += new System.EventHandler(this.quảnLýVậtPhẩmToolStripMenuItem_Click);
            // 
            // quảnLýTàiKhoảnNhânViênToolStripMenuItem
            // 
            this.quảnLýTàiKhoảnNhânViênToolStripMenuItem.Name = "quảnLýTàiKhoảnNhânViênToolStripMenuItem";
            this.quảnLýTàiKhoảnNhânViênToolStripMenuItem.Size = new System.Drawing.Size(274, 26);
            this.quảnLýTàiKhoảnNhânViênToolStripMenuItem.Text = "Quản lý tài khoản nhân viên";
            this.quảnLýTàiKhoảnNhânViênToolStripMenuItem.Click += new System.EventHandler(this.quảnLýTàiKhoảnNhânViênToolStripMenuItem_Click);
            // 
            // quảnLýKhachHangToolStripMenuItem
            // 
            this.quảnLýKhachHangToolStripMenuItem.Name = "quảnLýKhachHangToolStripMenuItem";
            this.quảnLýKhachHangToolStripMenuItem.Size = new System.Drawing.Size(274, 26);
            this.quảnLýKhachHangToolStripMenuItem.Text = "Quản lý khách hàng";
            this.quảnLýKhachHangToolStripMenuItem.Click += new System.EventHandler(this.quảnLýKhachHangToolStripMenuItem_Click);
            // 
            // mnuQLNhanSu
            // 
            this.mnuQLNhanSu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quảnLýKhachHangToolStripMenuItem,
            this.quảnLýTàiKhoảnNhânViênToolStripMenuItem});
            this.mnuQLNhanSu.Name = "mnuQLNhanSu";
            this.mnuQLNhanSu.Size = new System.Drawing.Size(141, 24);
            this.mnuQLNhanSu.Text = "Quản lý Tài Khoản";
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.thoátToolStripMenuItem.Text = "thoát";
            // 
            // đăngXuấtToolStripMenuItem
            // 
            this.đăngXuấtToolStripMenuItem.Name = "đăngXuấtToolStripMenuItem";
            this.đăngXuấtToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.đăngXuấtToolStripMenuItem.Text = "đăng xuất";
            this.đăngXuấtToolStripMenuItem.Click += new System.EventHandler(this.đăngXuấtToolStripMenuItem_Click);
            // 
            // đổiMậtKhẩuToolStripMenuItem
            // 
            this.đổiMậtKhẩuToolStripMenuItem.Name = "đổiMậtKhẩuToolStripMenuItem";
            this.đổiMậtKhẩuToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.đổiMậtKhẩuToolStripMenuItem.Text = "đổi mật khẩu";
            this.đổiMậtKhẩuToolStripMenuItem.Click += new System.EventHandler(this.đổiMậtKhẩuToolStripMenuItem_Click);
            // 
            // đăngNhậpToolStripMenuItem
            // 
            this.đăngNhậpToolStripMenuItem.Name = "đăngNhậpToolStripMenuItem";
            this.đăngNhậpToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.đăngNhậpToolStripMenuItem.Text = "đăng nhập";
            this.đăngNhậpToolStripMenuItem.Click += new System.EventHandler(this.đăngNhậpToolStripMenuItem_Click);
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.đăngNhậpToolStripMenuItem,
            this.đổiMậtKhẩuToolStripMenuItem,
            this.đăngXuấtToolStripMenuItem,
            this.thoátToolStripMenuItem});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(85, 24);
            this.mnuHeThong.Text = "Hệ thống";
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Yellow;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuKinhDoanh,
            this.mnuBaoCaoThongKe,
            this.trợGiúpToolStripMenuItem,
            this.mnuQLNhanSu,
            this.chuyểnĐổiDữLiệuToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(920, 28);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // chuyểnĐổiDữLiệuToolStripMenuItem
            // 
            this.chuyểnĐổiDữLiệuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.xMLToSQLToolStripMenuItem,
            this.sQLToXMLToolStripMenuItem});
            this.chuyểnĐổiDữLiệuToolStripMenuItem.Name = "chuyểnĐổiDữLiệuToolStripMenuItem";
            this.chuyểnĐổiDữLiệuToolStripMenuItem.Size = new System.Drawing.Size(147, 24);
            this.chuyểnĐổiDữLiệuToolStripMenuItem.Text = "Chuyển đổi dữ liệu";
            // 
            // xMLToSQLToolStripMenuItem
            // 
            this.xMLToSQLToolStripMenuItem.Name = "xMLToSQLToolStripMenuItem";
            this.xMLToSQLToolStripMenuItem.Size = new System.Drawing.Size(173, 26);
            this.xMLToSQLToolStripMenuItem.Text = "XML to SQL";
            this.xMLToSQLToolStripMenuItem.Click += new System.EventHandler(this.xMLToSQLToolStripMenuItem_Click);
            // 
            // sQLToXMLToolStripMenuItem
            // 
            this.sQLToXMLToolStripMenuItem.Name = "sQLToXMLToolStripMenuItem";
            this.sQLToXMLToolStripMenuItem.Size = new System.Drawing.Size(173, 26);
            this.sQLToXMLToolStripMenuItem.Text = "SQL  to XML";
            this.sQLToXMLToolStripMenuItem.Click += new System.EventHandler(this.sQLToXMLToolStripMenuItem_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Location = new System.Drawing.Point(0, 32);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(920, 97);
            this.panel1.TabIndex = 3;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // frmHeThong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(920, 657);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.panel1);
            this.Name = "frmHeThong";
            this.Text = "frmHeThong";
            this.Load += new System.EventHandler(this.frmHeThong_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblQuyen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripMenuItem từXMLSQLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem từSQLXMLToolStripMenuItem;
        //private System.Windows.Forms.ToolStripMenuItem chuyểnĐổiDữLiệuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem trợGiúpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCaoThongKe;
        private System.Windows.Forms.ToolStripMenuItem bánHàngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuKinhDoanh;
        private System.Windows.Forms.ToolStripMenuItem quảnLýTàiKhoảnNhânViênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýKhachHangToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuQLNhanSu;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đăngXuấtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đổiMậtKhẩuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đăngNhậpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripMenuItem chuyểnĐổiDữLiệuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xMLToSQLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sQLToXMLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýVậtPhẩmToolStripMenuItem;
    }
}