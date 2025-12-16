using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTruyenVaVatPham.Class
{
    public class LoaiSanPham
    {
        FileXml fx = new FileXml();

        // Lấy danh sách loại sản phẩm
        public DataTable LayDanhSach()
        {
            string path = Path.Combine(Application.StartupPath, "LoaiSanPham.xml");

            if (!File.Exists(path))
            {
                MessageBox.Show("Không tìm thấy file: " + path);
                return null;
            }

            DataSet ds = new DataSet();
            ds.ReadXml(path);

            return ds.Tables[0];
        }

        // Thêm loại sản phẩm
        public void Them(int maLoai, string tenLoai)
        {
            string noidung = $"<LoaiSanPham>" +
                             $"<MaLoai>{maLoai}</MaLoai>" +
                             $"<TenLoai>{tenLoai}</TenLoai>" +
                             $"</LoaiSanPham>";

            fx.Them("LoaiSanPham", noidung);
        }

        // Sửa loại sản phẩm
        public void Sua(int maLoai, string tenLoai)
        {
            string noidung = $"<MaLoai>{maLoai}</MaLoai>" +
                             $"<TenLoai>{tenLoai}</TenLoai>";

            fx.Sua("LoaiSanPham", "LoaiSanPham", "MaLoai", maLoai.ToString(), noidung);
        }

        // Xóa loại sản phẩm
        public void Xoa(int maLoai)
        {
            fx.Xoa("LoaiSanPham", "LoaiSanPham", "MaLoai", maLoai.ToString());
        }

        // Lấy danh sách sản phẩm thuộc một loại
        public DataTable LaySanPhamTheoLoai(int maLoai)
        {
            string path = Path.Combine(Application.StartupPath, "SanPham.xml");

            if (!File.Exists(path))
            {
                MessageBox.Show("Không tìm thấy file SanPham.xml");
                return null;
            }

            DataSet ds = new DataSet();
            ds.ReadXml(path);

            DataTable tbl = ds.Tables[0];

            // Lọc sản phẩm có MaLoai = input
            var ketQua = tbl.AsEnumerable()
                            .Where(row => row.Field<int>("MaLoai") == maLoai);

            if (!ketQua.Any())
                return null;

            return ketQua.CopyToDataTable();
        }
        public string LayTenLoaiTheoMa(int maLoai)
        {
            string path = Path.Combine(Application.StartupPath, "LoaiSanPham.xml");

            if (!File.Exists(path))
            {
                // Không thông báo lỗi ở đây để tránh làm phiền khi dùng nhiều lần (ví dụ trong DataGridView)
                return string.Empty;
            }

            try
            {
                DataSet ds = new DataSet();
                ds.ReadXml(path);

                if (ds.Tables.Count == 0 || !ds.Tables[0].Columns.Contains("MaLoai"))
                    return string.Empty;

                DataRow[] rows = ds.Tables[0].Select($"MaLoai = {maLoai}");

                if (rows.Length > 0)
                    return rows[0]["TenLoai"].ToString().Trim();
                else
                    return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
