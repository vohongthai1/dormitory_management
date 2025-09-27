using System;
using System.Data;
using System.Web.UI.WebControls;
using QuanLyKyTucXa.BLL;

namespace QuanLyKyTucXa.Code
{
    public partial class TrangChu : System.Web.UI.Page
    {
        Phong_BLL phongBLL = new Phong_BLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFilterDropDowns();
                LoadDanhSachPhong();
            }
        }

        private void LoadFilterDropDowns()
        {
            ddlToaNha.DataSource = phongBLL.LayDanhSachToaNha();
            ddlToaNha.DataTextField = "TenToa";
            ddlToaNha.DataValueField = "MaToa";
            ddlToaNha.DataBind();
            ddlToaNha.Items.Insert(0, new ListItem("Tất cả Tòa nhà", "0"));

            ddlTrangThai.Items.Insert(0, new ListItem("Tất cả Trạng thái", "Tất cả"));
            ddlTrangThai.Items.Add("Còn trống");
            ddlTrangThai.Items.Add("Đầy");
            ddlTrangThai.Items.Add("Bảo trì");
        }

        private void LoadDanhSachPhong()
        {
            string keyword = txtSearch.Text.Trim();
            string maToa = ddlToaNha.SelectedValue;
            string trangThai = ddlTrangThai.SelectedValue;

            DataTable dt = phongBLL.TimKiemPhong(keyword, maToa, trangThai);

            if (dt != null && dt.Rows.Count > 0)
            {
                rptPhong.DataSource = dt;
                rptPhong.DataBind();
                rptPhong.Visible = true;
                pnlNoRooms.Visible = false;
            }
            else
            {
                rptPhong.Visible = false;
                pnlNoRooms.Visible = true;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadDanhSachPhong();
        }
    }
}