using QuanLyKyTucXa.DAL;
using QuanLyKyTucXa.Helpers;
using System.Data;

namespace QuanLyKyTucXa.BLL
{
    public class TaiKhoan_BLL
    {
        private TaiKhoan_DAL dal = new TaiKhoan_DAL();

        public bool KiemTraDangNhap(string tenDangNhap, string matKhauDaMaHoa)
        {
            DataTable dt = dal.CheckLogin(tenDangNhap, matKhauDaMaHoa);
            return dt.Rows.Count > 0;
        }

        public string DangKyTaiKhoan(string tenDangNhap, string matKhau, string hoTen, string email)
        {
            if (dal.CheckUsernameExists(tenDangNhap))
            {
                return "Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.";
            }

            string matKhauDaMaHoa = PasswordHelper.ToSHA256(matKhau);

            if (dal.RegisterAccount(tenDangNhap, matKhauDaMaHoa, hoTen, email))
            {
                return "Success";
            }
            else
            {
                return "Đã có lỗi xảy ra trong quá trình đăng ký.";
            }
        }

        public string LayHoTen(string tenDangNhap)
        {
            return dal.GetHoTenByTenDangNhap(tenDangNhap);
        }
    }
}