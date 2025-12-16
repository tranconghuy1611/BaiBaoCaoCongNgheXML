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
    public partial class frmTaiKhoanNV : Form
    {
        private NhanVien nv = new NhanVien();
        public frmTaiKhoanNV()
        {
            InitializeComponent();
        }
        private void LamMoiTextBox()
        {
            txtMaNhanVien.Clear();
            txtTenNhanVien.Clear();
            txtMatKhau.Clear();
            txtChucVu.Clear();
            txtMaNhanVien.Focus();
        }
        private void LoadDanhSachNhanVien()
        {
            DataTable dt = nv.LayDS();
            if (dt != null && dt.Rows.Count > 0)
            {
                dgvTaiKhoanNhanVien.DataSource = dt;

                // Ẩn cột mật khẩu để bảo mật
                if (dgvTaiKhoanNhanVien.Columns["MatKhau"] != null)
                    dgvTaiKhoanNhanVien.Columns["MatKhau"].Visible = false;
            }
            else
            {
                dgvTaiKhoanNhanVien.DataSource = null;
                // Không hiện thông báo khi lần đầu mở (tránh làm phiền)
            }
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã Nhân Viên!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNhanVien.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTenNhanVien.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ Tên!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNhanVien.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập Mật Khẩu!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtChucVu.Text))
            {
                MessageBox.Show("Vui lòng nhập Chức Vụ!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtChucVu.Focus();
                return false;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (KiemTraDuLieu())
            {
                nv.Them(
                    txtMaNhanVien.Text.Trim(),
                    txtMatKhau.Text.Trim(),
                    txtTenNhanVien.Text.Trim(),
                    txtChucVu.Text.Trim()
                );

                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachNhanVien();
                LamMoiTextBox();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNhanVien.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa nhân viên \"{txtTenNhanVien.Text}\" không?\nHành động này không thể hoàn tác!",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                nv.Xoa(txtMaNhanVien.Text.Trim());
                MessageBox.Show("Xóa nhân viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachNhanVien();
                LamMoiTextBox();
            }
        }

        private void tbnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNhanVien.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên để sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (KiemTraDuLieu())
            {
                nv.Sua(
                    txtMaNhanVien.Text.Trim(),
                    txtMatKhau.Text.Trim(),
                    txtTenNhanVien.Text.Trim(),
                    txtChucVu.Text.Trim()
                );

                MessageBox.Show("Sửa nhân viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachNhanVien();
            }
        }

        private void dgvTaiKhoanNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvTaiKhoanNhanVien.Rows.Count - 1)
            {
                DataGridViewRow row = dgvTaiKhoanNhanVien.Rows[e.RowIndex];

                txtMaNhanVien.Text = row.Cells["MaNV"].Value?.ToString() ?? "";
                txtTenNhanVien.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                txtMatKhau.Text = row.Cells["MatKhau"].Value?.ToString() ?? "";
                txtChucVu.Text = row.Cells["ChucVu"].Value?.ToString() ?? "";
            }
        }

        private void frmTaiKhoanNV_Load(object sender, EventArgs e)
        {
            this.Text = "Quản Lý Tài Khoản Nhân Viên";
            LoadDanhSachNhanVien();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
