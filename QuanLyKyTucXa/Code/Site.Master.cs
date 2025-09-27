using System;
using System.Web.UI.WebControls;

namespace QuanLyKyTucXa.Code
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["TenDangNhap"] != null && Session["HoTen"] != null)
            {
                // Nếu ĐÃ đăng nhập, hiển thị lời chào và ẩn link đăng nhập
                pnlDaDangNhap.Visible = true;
                pnlChuaDangNhap.Visible = false;
                ltrHoTen.Text = Session["HoTen"].ToString();
            }
            else
            {
                // Nếu CHƯA đăng nhập, hiển thị link đăng nhập và ẩn lời chào
                pnlDaDangNhap.Visible = false;
                pnlChuaDangNhap.Visible = true;

                // --- PHẦN BẢO VỆ TRANG (ĐÃ CẬP NHẬT) ---
                string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);

                // Chỉ chuyển hướng nếu trang hiện tại KHÔNG PHẢI là trang Đăng nhập VÀ cũng KHÔNG PHẢI là Trang chủ
                if (currentPage.ToLower() != "dangnhapdangky.aspx" && currentPage.ToLower() != "trangchu.aspx")
                {
                    Response.Redirect("~/Code/DangNhapDangKy.aspx");
                }
            }
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Code/TrangChu.aspx");
        }
    }
}