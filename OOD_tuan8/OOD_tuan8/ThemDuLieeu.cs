using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLySachApp
{
    public partial class ThemDuLieeu : Form
    {
        // 🔹 Chuỗi kết nối (bạn chỉnh lại đường dẫn file .mdf của bạn)
        string strCon = @"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename=D:\Thuc hanh Csharp - VUA\lab_thuc_hanh-vnua\Lab06\ThucHanh1\QuanLySach.mdf;
        Integrated Security=True";

        SqlConnection sqlCon = null;

        public ThemDuLieeu()
        {
            InitializeComponent();
        }

        // 🔹 Mở kết nối
        private void MoKetNoi()
        {
            if (sqlCon == null)
                sqlCon = new SqlConnection(strCon);
            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();
        }

        // 🔹 Đóng kết nối
        private void DongKetNoi()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
                sqlCon.Close();
        }

        // 🔹 Hiển thị danh sách NXB
        private void HienThiDanhSachNXB()
        {
            try
            {
                MoKetNoi();
                SqlCommand sqlCmd = new SqlCommand("HienThiNXB", sqlCon);
                sqlCmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader reader = sqlCmd.ExecuteReader();
                lsvDanhSach.Items.Clear();

                while (reader.Read())
                {
                    string maNXB = reader.GetString(0);
                    string tenNXB = reader.GetString(1);
                    string diaChi = reader.GetString(2);

                    ListViewItem lvi = new ListViewItem(maNXB);
                    lvi.SubItems.Add(tenNXB);
                    lvi.SubItems.Add(diaChi);
                    lsvDanhSach.Items.Add(lvi);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị danh sách: " + ex.Message);
            }
            finally
            {
                DongKetNoi();
            }
        }

        // 🔹 Sự kiện khi form load
        private void ThemDuLieeu_Load(object sender, EventArgs e)
        {
            HienThiDanhSachNXB();
            txtMaNXB.Focus();
        }

        // 🔹 Nút Thêm Dữ Liệu
        private void btnThemDL_Click(object sender, EventArgs e)
        {
            try
            {
                MoKetNoi();
                SqlCommand sqlCmd = new SqlCommand("ThemDuLieu", sqlCon);
                sqlCmd.CommandType = CommandType.StoredProcedure;

                sqlCmd.Parameters.Add("@maNXB", SqlDbType.Char).Value = txtMaNXB.Text.Trim();
                sqlCmd.Parameters.Add("@tenNXB", SqlDbType.NVarChar, 100).Value = txtTenNXB.Text.Trim();
                sqlCmd.Parameters.Add("@diaChi", SqlDbType.NVarChar, 500).Value = txtDiaChi.Text.Trim();

                int kq = sqlCmd.ExecuteNonQuery();
                if (kq > 0)
                {
                    MessageBox.Show("Thêm dữ liệu thành công!");
                    HienThiDanhSachNXB();
                    txtMaNXB.Clear();
                    txtTenNXB.Clear();
                    txtDiaChi.Clear();
                    txtMaNXB.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dữ liệu: " + ex.Message);
            }
            finally
            {
                DongKetNoi();
            }
        }
    }
}