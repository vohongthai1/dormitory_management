using System;
using QuanLyKyTucXa.BLL;
using QuanLyKyTucXa.Helpers;

namespace QuanLyKyTucXa.Code
{
    public partial class DangNhapDangKy : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                lblThongBaoLogin.Text = "Vui lòng nhập đầy đủ thông tin.";
                return;
            }

            string matKhauDaMaHoa = PasswordHelper.ToSHA256(matKhau);
            TaiKhoan_BLL bll = new TaiKhoan_BLL();

            if (bll.KiemTraDangNhap(tenDangNhap, matKhauDaMaHoa))
            {
                string hoTen = bll.LayHoTen(tenDangNhap);
                Session["TenDangNhap"] = tenDangNhap;
                Session["HoTen"] = hoTen;
                Response.Redirect("TrangChu.aspx");
            }
            else
            {
                lblThongBaoLogin.Text = "Tên đăng nhập hoặc mật khẩu không chính xác.";
            }
        }

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTenDK.Text.Trim();
            string tenDangNhap = txtTenDangNhapDK.Text.Trim();
            string email = txtEmailDK.Text.Trim();
            string matKhau = txtMatKhauDK.Text.Trim();
            string xacNhanMK = txtXacNhanMK.Text.Trim();

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                lblThongBaoRegister.Text = "Vui lòng điền đầy đủ các trường.";
                lblThongBaoRegister.CssClass = "auth-message error";
                return;
            }

            if (matKhau != xacNhanMK)
            {
                lblThongBaoRegister.Text = "Mật khẩu xác nhận không khớp.";
                lblThongBaoRegister.CssClass = "auth-message error";
                return;
            }

            TaiKhoan_BLL bll = new TaiKhoan_BLL();
            string result = bll.DangKyTaiKhoan(tenDangNhap, matKhau, hoTen, email);

            if (result == "Success")
            {
                lblThongBaoRegister.Text = "Đăng ký thành công! Vui lòng chuyển qua tab Đăng nhập.";
                lblThongBaoRegister.CssClass = "auth-message success";
            }
            else
            {
                lblThongBaoRegister.Text = result;
                lblThongBaoRegister.CssClass = "auth-message error";
            }
        }
    }
}