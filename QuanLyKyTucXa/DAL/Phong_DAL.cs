using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyKyTucXa.DAL
{
    public class Phong_DAL : KetNoi
    {
        // MỚI: Phương thức lấy danh sách Tòa nhà để đổ vào DropDownList
        public DataTable GetToaNhaList()
        {
            DataTable dt = new DataTable();
            MoKetNoi();
            string sqlQuery = "SELECT MaToa, TenToa FROM ToaNha ORDER BY TenToa";
            SqlCommand cmd = new SqlCommand(sqlQuery, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            DongKetNoi();
            return dt;
        }

        // MỚI: Phương thức tìm kiếm phòng đa năng, thay thế cho GetAllPhong cũ
        public DataTable SearchPhong(string keyword, string maToa, string trangThai)
        {
            DataTable dt = new DataTable();
            MoKetNoi();

            // Câu lệnh SQL có join bảng và điều kiện WHERE cơ sở
            string sqlQuery = @"SELECT P.MaPhong, P.TenPhong, P.SucChua, P.DangSuDung, P.GiaPhong, P.TrangThai, P.HinhAnh, T.TenToa
                                FROM Phong AS P
                                JOIN ToaNha AS T ON P.MaToa = T.MaToa
                                WHERE 1=1";

            SqlCommand cmd = new SqlCommand();

            // Thêm điều kiện tìm kiếm nếu có
            if (!string.IsNullOrEmpty(keyword))
            {
                sqlQuery += " AND P.TenPhong LIKE @keyword";
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
            }
            // Giả sử giá trị "Tất cả" của dropdownlist là "0"
            if (!string.IsNullOrEmpty(maToa) && maToa != "0")
            {
                sqlQuery += " AND P.MaToa = @maToa";
                cmd.Parameters.AddWithValue("@maToa", maToa);
            }
            if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
            {
                sqlQuery += " AND P.TrangThai = @trangThai";
                cmd.Parameters.AddWithValue("@trangThai", trangThai);
            }

            cmd.CommandText = sqlQuery;
            cmd.Connection = conn;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            DongKetNoi();
            return dt;
        }
    }
}