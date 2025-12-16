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
    public class HoaDon
    {
        FileXml fx = new FileXml();

        public DataTable LayDanhSach()
        {
            string path = Path.Combine(Application.StartupPath, "HoaDon.xml");

            if (!File.Exists(path))
            {
                MessageBox.Show("Không tìm thấy file: " + path);
                return null;
            }

            DataSet ds = new DataSet();
            ds.ReadXml(path);

            return ds.Tables[0];
        }
       

        public string TaoMaHoaDonTuDong()
        {
            DataTable dt = fx.HienThi("HoaDon");
            int so = dt.Rows.Count + 1;
            return "HD" + DateTime.Now.ToString("ddMMyy") + so.ToString("000");
        }

        public void Them(string maHD, DateTime ngayLap, string maNV, string maKH, decimal tongTien)
        {
            string ngay = ngayLap.ToString("yyyy-MM-dd");
            string noidung = $"<HoaDon>" +
                            $"<MaHD>{maHD}</MaHD>" +
                            $"<NgayLap>{ngay}</NgayLap>" +
                            $"<MaNV>{maNV}</MaNV>" +
                            $"<MaKH>{maKH}</MaKH>" +
                            $"<TongTien>{tongTien}</TongTien>" +
                            $"</HoaDon>";
            fx.Them("HoaDon", noidung);
        }

        // Không sửa hóa đơn đã lập (chỉ xem)
        // Xóa hóa đơn (nếu cần hủy)
        public void Xoa(string maHD)
        {
            // Xóa cả chi tiết trước
            fx.ExecuteSQL($"DELETE FROM ChiTietHoaDon WHERE MaHD = '{maHD}'"); // nếu có dùng SQL
            fx.Xoa("ChiTietHoaDon", "ChiTietHoaDon", "MaHD", maHD);

            fx.Xoa("HoaDon", "HoaDon", "MaHD", maHD);
        }
    }
}
