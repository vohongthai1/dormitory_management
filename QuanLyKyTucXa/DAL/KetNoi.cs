using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;

namespace QuanLyKyTucXa.DAL
{
    public class KetNoi
    {
        // Thay thế chuỗi kết nối này bằng chuỗi kết nối của bạn
        // Bạn có thể lấy nó từ file Web.config để bảo mật hơn
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=D:\\ThuVien\\QuanLyKyTucXa\\QuanLyKyTucXa\\App_Data\\KTX.mdf;Integrated Security=True";

        protected SqlConnection conn = null;

        public void MoKetNoi()
        {
            if (conn == null)
            {
                conn = new SqlConnection(connectionString);
            }
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
        }

        public void DongKetNoi()
        {
            if (conn != null && conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }
}