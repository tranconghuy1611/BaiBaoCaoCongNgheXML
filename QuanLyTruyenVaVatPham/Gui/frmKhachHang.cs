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
    public partial class frmKhachHang : Form
    {
        KhachHang kh = new KhachHang();
        void LoadData()
        {
            DataTable dt = kh.LayDanhSach();
            if (dt != null)
                dgvKH.DataSource = dt;
        }
        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvKH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKH.Rows[e.RowIndex];

                txtMaKH.Text = row.Cells["MaKH"].Value.ToString();
                txtTenKH.Text = row.Cells["HoTen"].Value.ToString();
                txtSDT.Text = row.Cells["DienThoai"].Value.ToString();
                txtDiemTL.Text = row.Cells["DiemTichLuy"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                kh.Them(txtMaKH.Text, txtTenKH.Text, txtSDT.Text, int.Parse(txtDiemTL.Text));
                MessageBox.Show("Thêm thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                kh.Sua(txtMaKH.Text, txtTenKH.Text, txtSDT.Text, int.Parse(txtDiemTL.Text));
                MessageBox.Show("Sửa thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận",
       MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                kh.Xoa(txtMaKH.Text);
                MessageBox.Show("Xóa thành công!");
                LoadData();
            }
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            DataTable dt = kh.LayDanhSach();
            DataRow[] rows = dt.Select($"MaKH = '{txtMaKH.Text}'");

            if (rows.Length > 0)
            {
                DataRow r = rows[0];
                MessageBox.Show(
                    $"Mã KH: {r["MaKH"]}\n" +
                    $"Tên KH: {r["HoTen"]}\n" +
                    $"SĐT: {r["DienThoai"]}\n" +
                    $"Điểm tích lũy: {r["DiemTichLuy"]}"
                );
            }
            else
                MessageBox.Show("Không tìm thấy khách hàng!");
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DataTable dt = kh.LayDanhSach();
            DataRow[] result = dt.Select($"MaKH = '{txtTimKiem.Text}'");

            if (result.Length > 0)
            {
                dgvKH.DataSource = result.CopyToDataTable();
            }
            else
            {
                MessageBox.Show("Không tìm thấy khách hàng!");
            }
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
