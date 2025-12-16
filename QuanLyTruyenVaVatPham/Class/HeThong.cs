using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyTruyenVaVatPham.Class
{
    public class HeThong
    {
        FileXml Fxml = new FileXml();

        // Tạo tất cả file XML từ SQL (dùng lần đầu hoặc khi cần reset)
        public void TaoTatCaXML()
        {
            Fxml.TaoXML("LoaiSanPham", "LoaiSanPham");
            Fxml.TaoXML("SanPham", "SanPham");
            Fxml.TaoXML("KhachHang", "KhachHang");
            Fxml.TaoXML("NhanVien", "NhanVien");
            Fxml.TaoXML("HoaDon", "HoaDon");
            Fxml.TaoXML("ChiTietHoaDon", "ChiTietHoaDon");
        }

        // Đồng bộ từ XML → SQL (xóa hết rồi insert lại)
        private void CapNhatBang(string tenBang)
        {
            DataTable dt = Fxml.HienThi(tenBang);
            foreach (DataRow row in dt.Rows)
            {
                string sql = $"INSERT INTO {tenBang} VALUES (";
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string value = row[i].ToString().Replace("'", "''");
                    if (dt.Columns[i].DataType == typeof(string) || dt.Columns[i].DataType == typeof(DateTime))
                        sql += $"N'{value}'";
                    else
                        sql += $"{value}";

                    if (i < dt.Columns.Count - 1) sql += ",";
                }
                sql += ")";
                try { Fxml.ExecuteSQL(sql); }
                catch (Exception ex) { MessageBox.Show("Lỗi insert " + tenBang + ": " + ex.Message); }
            }
        }

        public void DongBoSQL()
        {
            // Xóa dữ liệu cũ
            Fxml.ExecuteSQL("DELETE FROM ChiTietHoaDon");
            Fxml.ExecuteSQL("DELETE FROM HoaDon");
            Fxml.ExecuteSQL("DELETE FROM SanPham");
            Fxml.ExecuteSQL("DELETE FROM KhachHang");
            Fxml.ExecuteSQL("DELETE FROM NhanVien");
            Fxml.ExecuteSQL("DELETE FROM LoaiSanPham");

            // Insert lại từ XML
            CapNhatBang("LoaiSanPham");
            CapNhatBang("NhanVien");
            CapNhatBang("KhachHang");
            CapNhatBang("SanPham");
            CapNhatBang("HoaDon");
            CapNhatBang("ChiTietHoaDon");

            MessageBox.Show("Đồng bộ dữ liệu sang SQL thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        // Đồng bộ từ SQL Server → XML (kéo dữ liệu từ server về máy)
        public void SQLVeXML()
        {
            try
            {
                string[] cacBang = { "LoaiSanPham", "NhanVien", "KhachHang", "SanPham", "HoaDon", "ChiTietHoaDon" };

                foreach (string bang in cacBang)
                {
                    // Lấy dữ liệu từ SQL
                    DataTable dt = Fxml.DocDuLieuTuSQL($"SELECT * FROM {bang}");

                    string path = Fxml.DuongDan(bang);

                    // Xóa file XML cũ nếu có
                    if (File.Exists(path))
                        File.Delete(path);

                    if (dt.Rows.Count > 0)
                    {
                        // Ghi dữ liệu mới vào XML
                        dt.WriteXml(path, XmlWriteMode.WriteSchema);
                    }
                    else
                    {
                        // Nếu bảng rỗng → tạo file XML rỗng có thẻ gốc
                        using (XmlTextWriter writer = new XmlTextWriter(path, Encoding.UTF8))
                        {
                            writer.Formatting = Formatting.Indented;
                            writer.WriteStartDocument();
                            writer.WriteStartElement(bang);
                            writer.WriteEndElement();
                            writer.WriteEndDocument();
                        }
                    }
                }

                MessageBox.Show("Đồng bộ từ SQL Server → XML thành công!\nDữ liệu trên máy đã được cập nhật mới nhất.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đồng bộ SQL → XML:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }
    }
}
