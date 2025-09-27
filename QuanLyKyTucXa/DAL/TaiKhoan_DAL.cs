using System.Data;
using System.Data.SqlClient;

namespace QuanLyKyTucXa.DAL
{
    public class TaiKhoan_DAL : KetNoi
    {
        public DataTable CheckLogin(string tenDangNhap, string matKhauDaMaHoa)
        {
            DataTable dt = new DataTable();
            MoKetNoi();
            string sqlQuery = "SELECT * FROM TaiKhoan WHERE TenDangNhap = @tdn AND MatKhau = @mk";
            SqlCommand cmd = new SqlCommand(sqlQuery, conn);
            cmd.Parameters.AddWithValue("@tdn", tenDangNhap);
            cmd.Parameters.AddWithValue("@mk", matKhauDaMaHoa);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            DongKetNoi();
            return dt;
        }

        public bool CheckUsernameExists(string tenDangNhap)
        {
            MoKetNoi();
            string sqlQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @tdn";
            SqlCommand cmd = new SqlCommand(sqlQuery, conn);
            cmd.Parameters.AddWithValue("@tdn", tenDangNhap);
            int count = (int)cmd.ExecuteScalar();
            DongKetNoi();
            return count > 0;
        }

        public bool RegisterAccount(string tenDangNhap, string matKhauDaMaHoa, string hoTen, string email)
        {
            try
            {
                MoKetNoi();
                string sqlQuery = "INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, Email) VALUES (@tdn, @mk, @ht, @email)";
                SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                cmd.Parameters.AddWithValue("@tdn", tenDangNhap);
                cmd.Parameters.AddWithValue("@mk", matKhauDaMaHoa);
                cmd.Parameters.AddWithValue("@ht", hoTen);
                cmd.Parameters.AddWithValue("@email", email);
                int result = cmd.ExecuteNonQuery();
                DongKetNoi();
                return result > 0;
            }
            catch
            {
                DongKetNoi();
                return false;
            }
        }

        public string GetHoTenByTenDangNhap(string tenDangNhap)
        {
            string hoTen = string.Empty;
            MoKetNoi();
            string sqlQuery = "SELECT HoTen FROM TaiKhoan WHERE TenDangNhap = @tdn";
            SqlCommand cmd = new SqlCommand(sqlQuery, conn);
            cmd.Parameters.AddWithValue("@tdn", tenDangNhap);
            object result = cmd.ExecuteScalar();
            if (result != null)
            {
                hoTen = result.ToString();
            }
            DongKetNoi();
            return hoTen;
        }
    }
}