using QuanLyKyTucXa.DAL;
using System.Data;

namespace QuanLyKyTucXa.BLL
{
    public class Phong_BLL
    {
        Phong_DAL phongDAL = new Phong_DAL();

        // MỚI: Gọi DAL để lấy danh sách tòa nhà
        public DataTable LayDanhSachToaNha()
        {
            return phongDAL.GetToaNhaList();
        }

        // MỚI: Gọi DAL để tìm kiếm phòng
        public DataTable TimKiemPhong(string keyword, string maToa, string trangThai)
        {
            return phongDAL.SearchPhong(keyword, maToa, trangThai);
        }
    }
}