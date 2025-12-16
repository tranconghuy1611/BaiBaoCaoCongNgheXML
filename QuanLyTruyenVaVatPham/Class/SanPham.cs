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
    public class SanPham
    {
        FileXml fx = new FileXml();

        public DataTable LayDanhSach()
        {
            string path = Path.Combine(Application.StartupPath, "SanPham.xml");

            if (!File.Exists(path))
            {
                MessageBox.Show("Không tìm thấy file: " + path);
                return null;
            }

            DataSet ds = new DataSet();
            ds.ReadXml(path);

            return ds.Tables[0];
        }

        public void Them(string maSP, string tenSP, int maLoai, string tacGia_HangSX, decimal giaBan, int soLuongTon, string hinhAnh)
        {
            string noidung = $"<SanPham>" +
                            $"<MaSP>{maSP}</MaSP>" +
                            $"<TenSP>{tenSP}</TenSP>" +
                            $"<MaLoai>{maLoai}</MaLoai>" +
                            $"<TacGia_HangSX>{tacGia_HangSX}</TacGia_HangSX>" +
                            $"<GiaBan>{giaBan}</GiaBan>" +
                            $"<SoLuongTon>{soLuongTon}</SoLuongTon>" +
                            $"<HinhAnh>{hinhAnh}</HinhAnh>" +
                            $"</SanPham>";
            fx.Them("SanPham", noidung);
        }

        public void Sua(string maSP, string tenSP, int maLoai, string tacGia_HangSX, decimal giaBan, int soLuongTon, string hinhAnh)
        {
            string noidung = $"<SanPham>" +                     // <-- Thêm thẻ <SanPham> bao ngoài
                            $"<MaSP>{maSP}</MaSP>" +
                            $"<TenSP>{tenSP}</TenSP>" +
                            $"<MaLoai>{maLoai}</MaLoai>" +
                            $"<TacGia_HangSX>{tacGia_HangSX}</TacGia_HangSX>" +
                            $"<GiaBan>{giaBan}</GiaBan>" +
                            $"<SoLuongTon>{soLuongTon}</SoLuongTon>" +
                            $"<HinhAnh>{hinhAnh}</HinhAnh>" +
                            $"</SanPham>";                              // <-- Đóng thẻ </SanPham>

            fx.Sua("SanPham", "SanPham", "MaSP", maSP, noidung);
        }

        public void Xoa(string maSP)
        {
            fx.Xoa("SanPham", "SanPham", "MaSP", maSP);
        }
    }
}
