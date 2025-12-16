using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTruyenVaVatPham.Class
{
    public class ChiTietHoaDon
    {
        FileXml fx = new FileXml();

        public DataTable LayChiTietTheoMaHD(string maHD)
        {
            DataTable dt = fx.HienThi("ChiTietHoaDon");
            dt.DefaultView.RowFilter = $"MaHD = '{maHD}'";
            return dt.DefaultView.ToTable();
        }

        public void Them(string maHD, string maSP, int soLuong, decimal donGia)
        {
            decimal thanhTien = soLuong * donGia;
            string noidung = $"<ChiTietHoaDon>" +
                            $"<MaHD>{maHD}</MaHD>" +
                            $"<MaSP>{maSP}</MaSP>" +
                            $"<SoLuong>{soLuong}</SoLuong>" +
                            $"<DonGia>{donGia}</DonGia>" +
                            $"</ChiTietHoaDon>";
            fx.Them("ChiTietHoaDon", noidung);
        }

        // Xóa toàn bộ chi tiết của 1 hóa đơn
        public void XoaTheoMaHD(string maHD)
        {
            DataTable dt = fx.HienThi("ChiTietHoaDon");
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                if (dt.Rows[i]["MaHD"].ToString() == maHD)
                    dt.Rows[i].Delete();
            }
            dt.WriteXml(fx.DuongDan("ChiTietHoaDon"), XmlWriteMode.WriteSchema);
        }
    }
}
