using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
namespace _1150080004_Lab6_NguyenVuGiaBao
{
    internal class Connect
    {
        String strCon = "Data Source=LAPTOP-KAKA43LR\\MSSQLSERVER02;Initial Catalog=QuanLyBanHang;User ID=sa;Password=***********;Trust Server Certificate=True";
        SqlConnection sqlCon = null;
        private void btnMoKetoi_Click(object sender, EventArgs e)
        {
            try
            {
                if (sqlCon == null)
                {
                    sqlCon = new SqlConnection(strCon);
                }
                if (sqlCon.State == ConnectionState.Closed)
                {
                    sqlCon.Open();
                    MessageBox.Show("Kết nối thành công");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btnDongKetNoi_Click(object sender, EventArgs e)
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
            {
                sqlCon.Close();
                MessageBox.Show("Đóng kết nối thành công!");
            }
            else
            {
                MessageBox.Show("Chưa tạo kết nối!");
            }
        }
        private void btnCount_Click(object sender, EventArgs e)
{
            // Mo ket noi
            if(sqlCon==null)
            {
                sqlCon = new SqlConnection(strCon);
            }
            if(sqlCon.State==ConnectionState.Closed)
            {
                sqlCon.Open();
            }
            // Doi tuong thuc thi truy van
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "select COU T(*) from SinhVien";
            // Gui truy van vao ket noi
            sqlCmd.Connection = sqlCon;
            // han ket qua
            int soLuongSV = (int)sqlCmd.ExecuteScalar();
            MessageBox.Show("So luong sinh vien la: " + soLuongSV);
        }
    }
}
