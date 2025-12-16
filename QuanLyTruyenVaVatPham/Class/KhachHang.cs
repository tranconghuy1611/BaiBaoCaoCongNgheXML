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
    public class KhachHang
    {
        FileXml fx = new FileXml();

        public DataTable LayDanhSach()
        {
            string path = Path.Combine(Application.StartupPath, "KhachHang.xml");

            if (!File.Exists(path))
            {
                MessageBox.Show("Không tìm thấy file: " + path);
                return null;
            }

            DataSet ds = new DataSet();
            ds.ReadXml(path);

            return ds.Tables[0];
        }

        public void Them(string maKH, string hoTen, string dienThoai, int diemTichLuy = 0)
        {
            string noidung = $"<KhachHang>" +
                            $"<MaKH>{maKH}</MaKH>" +
                            $"<HoTen>{hoTen}</HoTen>" +
                            $"<DienThoai>{dienThoai}</DienThoai>" +
                            $"<DiemTichLuy>{diemTichLuy}</DiemTichLuy>" +
                            $"</KhachHang>";
            fx.Them("KhachHang", noidung);
        }

        public void Sua(string maKH, string hoTen, string dienThoai, int diemTichLuy)
        {
            string noidung = $"<KhachHang>" +
                           $"<MaKH>{maKH}</MaKH>" +
                           $"<HoTen>{hoTen}</HoTen>" +
                           $"<DienThoai>{dienThoai}</DienThoai>" +
                           $"<DiemTichLuy>{diemTichLuy}</DiemTichLuy>" +
                           $"</KhachHang>";

            fx.Sua("KhachHang", "KhachHang", "MaKH", maKH, noidung);
        }

        public void Xoa(string maKH)
        {
            fx.Xoa("KhachHang", "KhachHang", "MaKH", maKH);
        }

        // Tìm khách hàng theo số điện thoại (dùng khi bán hàng)
        public DataRow TimKiemTheoSDT(string sdt)
        {
            DataTable dt = fx.HienThi("KhachHang");
            foreach (DataRow row in dt.Rows)
            {
                if (row["DienThoai"].ToString().Trim() == sdt)
                    return row;
            }
            return null;
        }
    }
}
