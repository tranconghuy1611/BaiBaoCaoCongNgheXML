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
    public partial class frmQuanLySanPham : Form
    {
        private SanPham sp = new SanPham();
        private LoaiSanPham lsp = new LoaiSanPham();
        private int maLoai;

        public frmQuanLySanPham(int maloai)
        {
            InitializeComponent();
            this.maLoai = maloai;
        }




        private void frmQuanLyVatPham_Load(object sender, EventArgs e)
        {
            // Hiển thị tiêu đề theo tên loại
            string tenLoai = lsp.LayTenLoaiTheoMa(maLoai);
            this.Text = "Quản Lý Thông Tin Sản Phẩm - " + tenLoai;
            ltt.Text = "Quản Lý " + tenLoai; // ltt là Label tiêu đề lớn

            // Load danh sách sản phẩm theo loại
            LoadDanhSachSanPham();
        }
        private void LoadDanhSachSanPham()
        {
            DataTable dt = lsp.LaySanPhamTheoLoai(maLoai);
            if (dt != null && dt.Rows.Count > 0)
            {
                dgvHang.DataSource = dt;

                // Ẩn cột MaLoai nếu không muốn hiện, hoặc thay bằng tên loại
                if (dgvHang.Columns["MaLoai"] != null)
                    dgvHang.Columns["MaLoai"].Visible = false;

                // Thêm cột tên loại (tùy chọn đẹp hơn)
                if (dgvHang.Columns.Contains("TenLoai") == false)
                {
                    dgvHang.Columns.Add("TenLoai", "Loại Sản Phẩm");
                }

                foreach (DataGridViewRow row in dgvHang.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        row.Cells["TenLoai"].Value = lsp.LayTenLoaiTheoMa(maLoai);
                    }
                }
            }
            else
            {
                dgvHang.DataSource = null;
                MessageBox.Show("Chưa có sản phẩm nào trong loại này!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (KiemTraDuLieu())
            {
                sp.Them(
                    txtMaSP.Text.Trim(),
                    txtTenSP.Text.Trim(),
                    maLoai,
                    txtTG.Text.Trim(),
                    decimal.Parse(txtDonGia.Text),
                    int.Parse(txtSoLuong.Text),
                    txtHA.Text.Trim() // hoặc lấy từ PictureBox
                );

                MessageBox.Show("Thêm sản phẩm thành công!");
                LoadDanhSachSanPham();
                LamMoiTextBox();
            }
        }
        private void LamMoiTextBox()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtTG.Clear();
            txtDonGia.Clear();
            txtSoLuong.Clear();
            txtHA.Clear();
            //pictureBox1.Image = null;
            txtMaSP.Focus();
        }
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã Sản Phẩm!");
                txtMaSP.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên Sản Phẩm!");
                txtTenSP.Focus();
                return false;
            }
            if (!decimal.TryParse(txtDonGia.Text, out _))
            {
                MessageBox.Show("Giá bán phải là số!");
                txtDonGia.Focus();
                return false;
            }
            if (!int.TryParse(txtSoLuong.Text, out _))
            {
                MessageBox.Show("Số lượng tồn phải là số nguyên!");
                txtSoLuong.Focus();
                return false;
            }
            return true;
        }
        //private void dgvHang_CellClick(object sender, DataGridViewCellEventArgs e)
        //        {

        //            }
        //        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để sửa!");
                return;
            }

            if (KiemTraDuLieu())
            {
                sp.Sua(
                    txtMaSP.Text.Trim(),
                    txtTenSP.Text.Trim(),
                    maLoai,
                    txtTG.Text.Trim(),
                    decimal.Parse(txtDonGia.Text),
                    int.Parse(txtSoLuong.Text),
                    txtHA.Text.Trim()
                );

                MessageBox.Show("Sửa sản phẩm thành công!");
                LoadDanhSachSanPham();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                sp.Xoa(txtMaSP.Text.Trim());
                MessageBox.Show("Xóa thành công!");
                LoadDanhSachSanPham();
                LamMoiTextBox();
            }
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            LoadDanhSachSanPham();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadDanhSachSanPham();
                return;
            }

            DataTable dt = lsp.LaySanPhamTheoLoai(maLoai);
            if (dt != null)
            {
                var ketqua = dt.AsEnumerable()
                    .Where(r => r.Field<string>("MaSP").Contains(tuKhoa) ||
                                r.Field<string>("TenSP").ToLower().Contains(tuKhoa.ToLower()));

                if (ketqua.Any())
                {
                    dgvHang.DataSource = ketqua.CopyToDataTable();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm nào!", "Kết quả tìm kiếm");
                    dgvHang.DataSource = null;
                }
            }
        }

        private void dgvHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvHang.Rows.Count - 1)
            {
                DataGridViewRow row = dgvHang.Rows[e.RowIndex];
                txtMaSP.Text = row.Cells["MaSP"].Value?.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value?.ToString();
                txtMaLoai.Text = row.Cells["MaLoai"].Value?.ToString();
                txtTG.Text = row.Cells["TacGia_HangSX"].Value?.ToString();
                txtDonGia.Text = row.Cells["GiaBan"].Value?.ToString();
                txtSoLuong.Text = row.Cells["SoLuongTon"].Value?.ToString();
                txtHA.Text = row.Cells["HinhAnh"].Value?.ToString();

                //// Hiển thị ảnh nếu có
                //if (!string.IsNullOrEmpty(txtHA.Text) && File.Exists(txtHA.Text))
                //{
                //    //pictureBox1.ImageLocation = txtHinhAnh.Text;
                //}
                //else
                //{
                //    pictureBox1.Image = null;
                //}
            }
        }
    }
}
