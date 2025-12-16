using QuanLyTruyenVaVatPham.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTruyenVaVatPham.Gui
{
    public partial class frmHeThong : Form
    {
        HeThong ht = new HeThong();

        // Ensure the chuyểnĐổiDữLiệuToolStripMenuItem is accessible by changing its access modifier to public.  
        // Locate the declaration of chuyểnĐổiDữLiệuToolStripMenuItem in frmHeThong.Designer.cs or frmHeThong.cs and modify it as follows:

        //public ToolStripMenuItem chuyểnĐổiDữLiệuToolStripMenuItem;

        public frmHeThong()
        {
            InitializeComponent();
            VisibleMenuCDL();
            VisibleMenuNS();
            VisibleMenuKD();
            VisibleMenuTK();
        }
        public string QuyenText
        {
            get { return lblQuyen.Text; }
            set { lblQuyen.Text = value; }
        }
        public string HoTenText
        {
            get { return lblHoTen.Text; }
            set { lblHoTen.Text = value; }
        }
        public void VisibleMenuNS()
        {
            mnuQLNhanSu.Visible = false;
        }
        public void VisibleMenuCDL()
        {
            chuyểnĐổiDữLiệuToolStripMenuItem.Visible = false;
        }
        public void VisibleMenuKD()
        {
            mnuKinhDoanh.Visible = false;
        }
        public void VisibleMenuTK()
        {
            mnuBaoCaoThongKe.Visible = false;
        }
        public void ShowMenuNS()
        {
            mnuQLNhanSu.Visible = true;
        }
        public void ShowMenuCDL()
        {
            chuyểnĐổiDữLiệuToolStripMenuItem.Visible = true;
        }
        public void ShowMenuKD()
        {
            mnuKinhDoanh.Visible = true;
        }
        public void ShowMenuTK()
        {
            mnuBaoCaoThongKe.Visible = true;
        }


        private void frmHeThong_Load(object sender, EventArgs e)
        {
            this.Text = "HỆ THỐNG QUẢN LÝ SHOP TRUYỆN & VẬT PHẨM";
            //this.WindowState = FormWindowState.Maximized;
            this.IsMdiContainer = true; 
            try
            {
                ht.TaoTatCaXML();
            }
            catch (Exception ex)
            {
                Console.WriteLine("lỗi thấy mẹ", ex);
            }
        }
        private bool CheckForm(string nameForm)
        {
            bool check = false;
            foreach (Form frm in this.MdiChildren)
                if (frm.Name == nameForm)
                {
                    check = true;
                    break;
                }
            return check;

        }
        private void ActivateForm(string nameForm)
        {
            foreach (Form frm in this.MdiChildren)
                if (frm.Name == nameForm)
                {
                    frm.Activate();
                    break;
                }
        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!CheckForm("frmDangNhap"))
            {
                Form frm = new frmDangNhap();
                frm.MdiParent = this;
                frm.Show();
            }
            else
            {
                ActivateForm("frmDangNhap");
            }
        }


        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string[] tt = this.Tag.ToString().Split('|');
            string maNV = tt[0];  

            frmDoiMatKhau frm = new frmDoiMatKhau(maNV);
            frm.ShowDialog();
        }

        private void bánHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLySanPham frm = new frmQuanLySanPham(1);
            frm.Show();
        }

        private void quảnLýKhachHangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKhachHang frmKhachHang = new frmKhachHang();
            frmKhachHang.Show();
        }

        private void quảnLýTàiKhoảnNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTaiKhoanNV frmTaiKhoanNV = new frmTaiKhoanNV();
            frmTaiKhoanNV.Show();
        }

        private void quảnLýVậtPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLySanPham frm = new frmQuanLySanPham(2);
            frm.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void mnuBaoCaoThongKe_Click(object sender, EventArgs e)
        {
            frmHoaDon frmHoaDon = new frmHoaDon();
            frmHoaDon.Show();
        }

        private void xMLToSQLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
        "Đồng bộ dữ liệu từ XML → SQL Server?\n\n" +
        "• Tất cả dữ liệu hiện tại trong SQL sẽ bị XÓA.\n" +
        "• Dữ liệu từ file XML sẽ được đưa lên SQL Server.\n\n" +
        "Chỉ thực hiện khi bạn chắc chắn XML là nguồn dữ liệu chính xác nhất!\n\n" +
        "Bạn có muốn tiếp tục?",
        "Xác nhận đồng bộ XML → SQL",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    Application.DoEvents();

                    ht.DongBoSQL();

                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Đồng bộ XML → SQL thành công!\nBây giờ bạn có thể dùng SQL để báo cáo, backup...",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Lỗi khi đồng bộ XML → SQL:\n" + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void sQLToXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
        "Đồng bộ dữ liệu từ SQL Server → XML?\n\n" +
        "• Tất cả file XML hiện tại sẽ bị GHI ĐÈ.\n" +
        "• Dữ liệu từ SQL Server sẽ được đưa về máy.\n\n" +
        "Chỉ dùng khi SQL Server có dữ liệu mới nhất (ví dụ: từ máy chủ, từ quản lý trung tâm)\n\n" +
        "Tiếp tục?",
        "Xác nhận đồng bộ SQL → XML",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    Application.DoEvents();

                    ht.SQLVeXML();

                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Đồng bộ SQL → XML thành công!\nDữ liệu trên máy đã được cập nhật từ server.",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Lỗi khi đồng bộ SQL → XML:\n" + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
        "Bạn có chắc muốn đăng xuất?",
        "Đăng xuất",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {

                VisibleMenuNS();
                VisibleMenuCDL();
                VisibleMenuKD();
                VisibleMenuTK();

                lblHoTen.Text = "";
                lblQuyen.Text = "";

                foreach (Form frm in this.MdiChildren)
                {
                    frm.Close();
                }

                frmDangNhap frmLogin = new frmDangNhap();
                frmLogin.MdiParent = this;
                frmLogin.Show();
            }
        }
    }
}
