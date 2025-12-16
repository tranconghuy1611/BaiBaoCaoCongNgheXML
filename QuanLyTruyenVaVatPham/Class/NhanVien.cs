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
    public class NhanVien
    {
        FileXml fx = new FileXml();
        public DataTable LayDS()
        {
            string path = Path.Combine(Application.StartupPath, "NhanVien.xml");

            if (!File.Exists(path))
            {
                MessageBox.Show("Không tìm thấy file: " + path);
                return null;
            }

            DataSet ds = new DataSet();
            ds.ReadXml(path);

            return ds.Tables[0];
        }


        public void Them(string maNV, string matKhau, string hoTen, string chucVu)
        {
            string nd = $"<NhanVien><MaNV>{maNV}</MaNV><MatKhau>{matKhau}</MatKhau><HoTen>{hoTen}</HoTen><ChucVu>{chucVu}</ChucVu></NhanVien>";
            fx.Them("NhanVien", nd);
        }
        public void Sua(string maNV, string matKhau, string hoTen, string chucVu)
        {
            string nd = $"<NhanVien>" +                          // Thêm thẻ bao ngoài
                        $"<MaNV>{maNV}</MaNV>" +
                        $"<MatKhau>{matKhau}</MatKhau>" +
                        $"<HoTen>{hoTen}</HoTen>" +
                        $"<ChucVu>{chucVu}</ChucVu>" +
                        $"</NhanVien>";                          // Đóng thẻ
            fx.Sua("NhanVien", "NhanVien", "MaNV", maNV, nd);
        }

        public void Xoa(string maNV) => fx.Xoa("NhanVien", "NhanVien", "MaNV", maNV);

        public bool DangNhap(string maNV, string matKhau)
        {
            DataTable dt = LayDS();
            foreach (DataRow r in dt.Rows)
                if (r["MaNV"].ToString() == maNV && r["MatKhau"].ToString() == matKhau)
                    return true;
            return false;
        }
        public bool DoiMatKhau(string maNV, string matKhauMoi)
        {
            DataTable dt = LayDS();

            foreach (DataRow r in dt.Rows)
            {
                if (r["MaNV"].ToString() == maNV)
                {
                    r["MatKhau"] = matKhauMoi;
                    dt.WriteXml(Path.Combine(Application.StartupPath, "NhanVien.xml"));
                    return true;
                }
            }
            return false;
        }
    }
}
