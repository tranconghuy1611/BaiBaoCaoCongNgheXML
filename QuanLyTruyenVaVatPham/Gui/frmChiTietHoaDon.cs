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
    public partial class frmChiTietHoaDon : Form
    {
        private ChiTietHoaDon cthd = new ChiTietHoaDon();
        private SanPham spClass = new SanPham();
        private DataTable dtChiTiet = new DataTable();
        public decimal TongTien { get; private set; } = 0;
        private string MaHD;
        public frmChiTietHoaDon(string maHD)
        {
            InitializeComponent();
            this.MaHD = maHD;
        }

        private void frmChiTietHoaDon_Load(object sender, EventArgs e)
        {
            txtMaHD.Text = MaHD;
            txtMaHD.ReadOnly = true;
            txtDonGia.ReadOnly = true;

            // Tạo bảng tạm để lưu chi tiết đang lập
            dtChiTiet.Columns.Add("MaSP", typeof(string));
            dtChiTiet.Columns.Add("TenSP", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("DonGia", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));

            dtgHoaDon.DataSource = dtChiTiet;  // dgv là tên DataGridView bạn đã kéo ở dưới cùng

            LoadSanPhamVaoCombo();
            TinhTongTien();
        }
        private void LoadSanPhamVaoCombo()
        {
            DataTable dtSP = spClass.LayDanhSach();
            if (dtSP != null)
            {
                cboSanPham.DataSource = dtSP;
                cboSanPham.DisplayMember = "TenSP";
                cboSanPham.ValueMember = "MaSP";
            }
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue != null)
            {
                string maSP = cboSanPham.SelectedValue.ToString();
                DataRow sp = spClass.LayDanhSach().AsEnumerable()
                    .FirstOrDefault(r => r.Field<string>("MaSP") == maSP);

                if (sp != null)
                {
                    txtDonGia.Text = decimal.Parse(sp["GiaBan"].ToString()).ToString("#,##0");
                    txtSoLuong.Text = "1";
                    txtSoLuong.Focus();
                    txtSoLuong.SelectAll();
                }
            }
        }
        private void TinhTongTien()
        {
            TongTien = dtChiTiet.AsEnumerable().Sum(r => r.Field<decimal>("ThanhTien"));
            // Nếu bạn thêm Label Tổng tiền ở dưới dgv thì dùng: lblTongTien.Text = TongTien.ToString("#,##0") + " đ";
        }

        private void dtgHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void txtSoLuong_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnThem.PerformClick();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            string maSP = cboSanPham.SelectedValue.ToString();
            string tenSP = cboSanPham.Text;
            decimal donGia = decimal.Parse(txtDonGia.Text.Replace(",", ""));
            decimal thanhTien = sl * donGia;

            // Nếu đã có sản phẩm này thì cộng dồn số lượng
            DataRow existing = dtChiTiet.AsEnumerable().FirstOrDefault(r => r.Field<string>("MaSP") == maSP);
            if (existing != null)
            {
                int slCu = (int)existing["SoLuong"];
                existing["SoLuong"] = slCu + sl;
                existing["ThanhTien"] = (slCu + sl) * donGia;
            }
            else
            {
                dtChiTiet.Rows.Add(maSP, tenSP, sl, donGia, thanhTien);
            }

            TinhTongTien();
            cboSanPham.Focus();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Chưa chọn sản phẩm nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lưu tất cả chi tiết vào file XML
            foreach (DataRow row in dtChiTiet.Rows)
            {
                cthd.Them(
                    MaHD,
                    row["MaSP"].ToString(),
                    (int)row["SoLuong"],
                    (decimal)row["DonGia"]
                );
            }

            TongTien = dtChiTiet.AsEnumerable().Sum(r => r.Field<decimal>("ThanhTien"));
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgHoaDon.CurrentRow != null && !dtgHoaDon.CurrentRow.IsNewRow)
            {
                if (MessageBox.Show("Xóa sản phẩm này khỏi hóa đơn?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dtgHoaDon.Rows.Remove(dtgHoaDon.CurrentRow);
                    TinhTongTien();
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (dtChiTiet.Rows.Count > 0)
            {
                if (MessageBox.Show("Bạn có muốn hủy hóa đơn đang lập?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }
    }
}
