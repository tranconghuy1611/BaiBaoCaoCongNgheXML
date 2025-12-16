using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTruyenVaVatPham.Class;

namespace QuanLyTruyenVaVatPham.Gui
{
    public partial class frmDoiMatKhau : Form
    {
        NhanVien nv = new NhanVien();
        private string maNV;
        public frmDoiMatKhau(string maNV)
        {
            InitializeComponent();
            this.maNV = maNV;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            txtMatKhauCu.Clear();
            txtMatKhauMoi.Clear();
            txtNhapLai.Clear();
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            string oldPass = txtMatKhauCu.Text;
            string newPass = txtMatKhauMoi.Text;
            string confirmPass = txtNhapLai.Text;

            if (string.IsNullOrEmpty(oldPass) ||
                string.IsNullOrEmpty(newPass) ||
                string.IsNullOrEmpty(confirmPass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // kiểm tra mật khẩu cũ
            if (!nv.DangNhap(maNV, oldPass))
            {
                MessageBox.Show("Mật khẩu cũ không đúng!");
                return;
            }

            // kiểm tra nhập lại mật khẩu
            if (newPass != confirmPass)
            {
                MessageBox.Show("Mật khẩu mới không trùng khớp!");
                return;
            }

            // Đổi mật khẩu
            if (nv.DoiMatKhau(maNV, newPass))
            {
                MessageBox.Show("Đổi mật khẩu thành công!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Không thể đổi mật khẩu!");
            }
        }
    }
}
