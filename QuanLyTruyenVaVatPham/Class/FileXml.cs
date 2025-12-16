using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Windows.Forms;

namespace QuanLyTruyenVaVatPham.Class
{
    public class FileXml
    {
        private readonly string Conn = "Data Source=LAPTOP-TSJB60FC;Initial Catalog=QuanLyShopTruyenVaVatPham;Integrated Security=true";

        public string DuongDan(string tenFile)
        {
            return Path.Combine(Application.StartupPath, tenFile + ".xml");
        }

        // HÀM CHUẨN: Đọc XML → DataTable (giống hệt các hàm LayDanhSach() bạn thích)
        public DataTable HienThi(string tenFile)
        {
            string path = DuongDan(tenFile);

            if (!File.Exists(path))
            {
                // Không hiện MessageBox ở đây (tránh spam khi load nhiều lần)
                // Các form sẽ tự kiểm tra null và xử lý
                return null;
            }

            try
            {
                DataSet ds = new DataSet();
                ds.ReadXml(path);

                if (ds.Tables.Count > 0)
                    return ds.Tables[0];
                else
                    return null; // File rỗng
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể đọc file {tenFile}.xml\nLỗi: {ex.Message}\n\n" +
                                "File có thể bị hỏng, đang mở bởi chương trình khác, hoặc cấu trúc XML sai.",
                                "Lỗi đọc dữ liệu XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Tạo XML từ SQL với tên root sạch
        public void TaoXML(string tenBang, string tenRoot)
        {
            using (SqlConnection con = new SqlConnection(Conn))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter($"SELECT * FROM {tenBang}", con);
                DataSet ds = new DataSet("Root");
                da.Fill(ds, tenBang);
                ds.Tables[0].TableName = tenRoot;
                ds.WriteXml(DuongDan(tenRoot), XmlWriteMode.WriteSchema);
            }
        }

        // Thêm node vào XML
        public void Them(string tenFile, string noiDungXml)
        {
            string path = DuongDan(tenFile);
            XmlDocument doc = new XmlDocument();

            if (!File.Exists(path))
            {
                doc.LoadXml("<Root></Root>");
            }
            else
            {
                doc.Load(path);
            }

            XmlDocumentFragment frag = doc.CreateDocumentFragment();
            frag.InnerXml = noiDungXml;
            doc.DocumentElement.AppendChild(frag);
            doc.Save(path);
        }

        // Xóa node
        public void Xoa(string tenFile, string tenNode, string truong, string giaTri)
        {
            string path = DuongDan(tenFile);
            if (!File.Exists(path)) return;

            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            XmlNode node = doc.SelectSingleNode($"//{tenNode}[{truong}='{giaTri}']");
            if (node != null)
            {
                node.ParentNode.RemoveChild(node);
                doc.Save(path);
            }
        }

        // Sửa node
        public void Sua(string tenFile, string tenNode, string truongKhoa, string giaTriKhoa, string noiDungMoi)
        {
            string path = DuongDan(tenFile);
            if (!File.Exists(path)) return;

            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            XmlNode old = doc.SelectSingleNode($"//{tenNode}[{truongKhoa}='{giaTriKhoa}']");
            if (old != null)
            {
                XmlDocumentFragment frag = doc.CreateDocumentFragment();
                frag.InnerXml = noiDungMoi;
                old.ParentNode.ReplaceChild(frag.FirstChild, old);
                doc.Save(path);
            }
        }

        // Thực thi SQL không trả về dữ liệu
        public void ExecuteSQL(string sql)
        {
            using (SqlConnection con = new SqlConnection(Conn))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.ExecuteNonQuery();
            }
        }
        // Đọc dữ liệu từ SQL Server → trả về DataTable
        public DataTable DocDuLieuTuSQL(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(Conn))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối SQL Server:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }
    }
}
