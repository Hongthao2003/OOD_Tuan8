using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLySachApp
{
    public partial class Form1 : Form
    {
        // Chuỗi kết nối (đổi đường dẫn đến file .mdf của bạn)
        string strCon = @"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename=D:\Thuc hanh Csharp - VUA\lab_thuc_hanh-vnua\Lab06\ThucHanh1\QuanLySach.mdf;
        Integrated Security=True";

        SqlConnection sqlCon = null;

        public Form1()
        {
            InitializeComponent();
        }

        // Mở kết nối
        private void MoKetNoi()
        {
            if (sqlCon == null)
                sqlCon = new SqlConnection(strCon);
            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();
        }

        // Đóng kết nối
        private void DongKetNoi()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
                sqlCon.Close();
        }

        // Hiển thị danh sách NXB
        private void HienThiDanhSachNXB()
        {
            try
            {
                MoKetNoi();
                SqlCommand sqlCmd = new SqlCommand
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandText = "HienThiNXB",
                    Connection = sqlCon
                };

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
                MessageBox.Show("Lỗi hiển thị danh sách NXB: " + ex.Message);
            }
            finally
            {
                DongKetNoi();
            }
        }

        // Form load
        private void Form1_Load(object sender, EventArgs e)
        {
            HienThiDanhSachNXB();
        }

        // Khi chọn một dòng trong ListView
        private void lsvDanhSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDanhSach.SelectedItems.Count == 0)
                return;

            string maNXB = lsvDanhSach.SelectedItems[0].SubItems[0].Text;
            HienThiThongTinNXBTheoMa(maNXB);
        }

        // Hiển thị chi tiết NXB
        private void HienThiThongTinNXBTheoMa(string maNXB)
        {
            try
            {
                MoKetNoi();

                SqlCommand sqlCmd = new SqlCommand
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandText = "HienThiChiTietNXB",
                    Connection = sqlCon
                };

                sqlCmd.Parameters.Add(new SqlParameter("@MaNXB", SqlDbType.Char)).Value = maNXB;

                SqlDataReader reader = sqlCmd.ExecuteReader();

                txtMaNXB.Text = txtTenNXB.Text = txtDiaChi.Text = "";

                if (reader.Read())
                {
                    txtMaNXB.Text = reader.GetString(0);
                    txtTenNXB.Text = reader.GetString(1);
                    txtDiaChi.Text = reader.GetString(2);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị chi tiết NXB: " + ex.Message);
            }
            finally
            {
                DongKetNoi();
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            HienThiDanhSachNXB();
        }
    }
}
