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
    public partial class frmHoaDon : Form
    {
        private HoaDon hd = new HoaDon();
        private NhanVien nv = new NhanVien();
        private KhachHang kh = new KhachHang();
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            this.Text = "Quản Lý Hóa Đơn";
            dateTimePicker1.Value = DateTime.Today;
            LoadDanhSachHoaDon();
            LoadComboBoxNhanVien();
            LoadComboBoxKhachHang();
        }
        private void LoadDanhSachHoaDon()
        {
            DataTable dt = hd.LayDanhSach();
            if (dt != null && dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
            }
            else
            {
                dataGridView1.DataSource = null;
            }
        }
        private void LoadComboBoxNhanVien()
        {
            DataTable dtNV = nv.LayDS();
            if (dtNV != null)
            {
                cboMaNV.DataSource = dtNV;
                cboMaNV.DisplayMember = "HoTen";
                cboMaNV.ValueMember = "MaNV";
            }
        }
        private void LoadComboBoxKhachHang()
        {
            DataTable dtKH = kh.LayDanhSach();
            if (dtKH != null)
            {
                cboKH.DataSource = dtKH;
                cboKH.DisplayMember = "HoTen";
                cboKH.ValueMember = "MaKH";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
            {
                txtMaHD.Text = hd.TaoMaHoaDonTuDong();
            }

            if (string.IsNullOrWhiteSpace(cboKH.ValueMember))
            {
                MessageBox.Show("Vui lòng nhập Mã Khách Hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKH.Focus();
                return;
            }

            // Mở form chi tiết hóa đơn để nhập sản phẩm
            using (frmChiTietHoaDon frmCT = new frmChiTietHoaDon(txtMaHD.Text))
            {
                if (frmCT.ShowDialog() == DialogResult.OK)
                {
                    decimal tongTien = frmCT.TongTien;
                    hd.Them(txtMaHD.Text, dateTimePicker1.Value, cboMaNV.SelectedValue.ToString(), cboKH.SelectedValue.ToString(), tongTien);
                    MessageBox.Show($"Lập hóa đơn thành công!\nMã HD: {txtMaHD.Text}\nTổng tiền: {tongTien:#,##0} đ",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadDanhSachHoaDon();
                    LamMoi();
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaHD.Text))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa hóa đơn {txtMaHD.Text}?\nHành động này sẽ xóa luôn chi tiết hóa đơn và không thể hoàn tác!",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                hd.Xoa(txtMaHD.Text);
                MessageBox.Show("Xóa hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachHoaDon();
                LamMoi();
            }

        }
        private void LamMoi()
        {
            txtMaHD.Text = hd.TaoMaHoaDonTuDong();
            cboKH.SelectedIndex = 0;
            txtTongTien.Clear();
            dateTimePicker1.Value = DateTime.Today;
            cboMaNV.SelectedIndex = 0;
            txtMaHD.Enabled = false;
            txtTongTien.Enabled = false;
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            btnThem_Click(sender, e);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count - 1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtMaHD.Text = row.Cells["MaHD"].Value?.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["NgayLap"].Value);
                cboMaNV.SelectedValue = row.Cells["MaNV"].Value?.ToString() ?? "";
                cboKH.SelectedValue = row.Cells["MaKH"].Value?.ToString();
                txtTongTien.Text = decimal.Parse(row.Cells["TongTien"].Value.ToString()).ToString("#,##0");
            }
        }
    }
}
