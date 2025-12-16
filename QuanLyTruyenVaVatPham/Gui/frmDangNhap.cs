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
    public partial class frmDangNhap : Form
    {
        NhanVien nv = new NhanVien();

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            
            this.Text = "ĐĂNG NHẬP HỆ THỐNG";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            txtTenDN.Focus();
        }

        // Cho phép nhấn Enter để đăng nhập
        private void txtMK_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap.PerformClick();
            }
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnDangNhap_Click_1(object sender, EventArgs e)
        {
            string maNV = txtTenDN.Text.Trim();
            string matKhau = txtMK.Text.Trim();

            if (maNV == "" || matKhau == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDN.Focus();
                return;
            }

            // Đảm bảo file XML đã được tạo
            DataTable dt = nv.LayDS();
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu nhân viên!\nHãy chạy 'Tạo tất cả XML' trước.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra đăng nhập
            if (nv.DangNhap(maNV, matKhau))
            {
                // Lấy thông tin nhân viên hiện tại
                DataRow row = dt.Select($"MaNV = '{maNV}'")[0];
                string hoTen = row["HoTen"].ToString();
                string chucVu = row["ChucVu"].ToString();

                MessageBox.Show($"Chào mừng {chucVu}!\n{hoTen}",
                    "Đăng nhập thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Truyền thông tin sang form chính (frmHeThong)
                frmHeThong frmMain = (frmHeThong)this.MdiParent;

                // Ẩn menu Đăng nhập
                //frmMain.đăngNhậpToolStripMenuItem.Visible = false;

                // Hiện các menu theo quyền
                if (chucVu.ToLower().Contains("quản lý") || chucVu.ToLower().Contains("admin"))
                {
                    // Quản lý được làm tất cả
                    //frmMain.quảnLýToolStripMenuItem.Visible = true; // nếu bạn để trong nhóm Quản lý
                    //frmMain.nhânVienToolStripMenuItem.Visible = true;
                    //frmMain.sảnPhẩmToolStripMenuItem.Visible = true;
                    //frmMain.loạiSảnPhẩmToolStripMenuItem.Visible = true;
                    //frmMain.kháchHàngToolStripMenuItem.Visible = true;
                    //frmMain.hóaĐơnToolStripMenuItem.Visible = true;
                    frmMain.ShowMenuNS();
                    frmMain.ShowMenuCDL();
                    frmMain.ShowMenuKD();
                    frmMain.ShowMenuTK();
                }
                else
                {
                    // Nhân viên thường chỉ được bán hàng
                    //frmMain.quảnLýToolStripMenuItem.Visible = false;
                    //frmMain.nhânVienToolStripMenuItem.Visible = false;
                    //frmMain.sảnPhẩmToolStripMenuItem.Visible = false;
                    //frmMain.loạiSảnPhẩmToolStripMenuItem.Visible = false;
                    //frmMain.kháchHàngToolStripMenuItem.Visible = false;
                    //frmMain.hóaĐơnToolStripMenuItem.Visible = false;
                    //frmMain.chuyểnĐổiDữLiệuToolStripMenuItem.Visible = true;
                    frmMain.VisibleMenuNS();
                    frmMain.VisibleMenuCDL();
                    frmMain.ShowMenuKD();
                    frmMain.ShowMenuTK();
                }

                // Ghi thông tin người đang đăng nhập (dùng cho frmBanHang)
                frmMain.Tag = maNV + "|" + hoTen + "|" + chucVu;
                frmMain.QuyenText = chucVu;
                frmMain.HoTenText = hoTen;

                // Đóng form đăng nhập
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai Tên đăng nhập hoặc Mật khẩu!",
                    "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMK.Clear();
                txtMK.Focus();
            }
        }
    }
}
