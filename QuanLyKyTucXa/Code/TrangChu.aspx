<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Code/Site.Master" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="QuanLyKyTucXa.Code.TrangChu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../Css/trang_chu.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- 🔹 HERO BANNER -->
    <div class="hero-banner">
        <div class="hero-content">
            <h1>Chào mừng đến với Ký túc xá Đại học Duy Tân</h1>
            <p>Không gian sống hiện đại, an toàn và tiện nghi dành cho sinh viên.</p>
        </div>
    </div>

    <!-- 🔹 DANH SÁCH PHÒNG -->
    <div class="main-panel-header">
        <h1 class="page-title">Danh sách phòng</h1>
    </div>

    <!-- Bộ lọc tìm kiếm -->
    <div class="filter-bar">
        <div class="filter-group">
            <label for="<%= txtSearch.ClientID %>">Tìm theo tên phòng</label>
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Nhập tên phòng..."></asp:TextBox>
        </div>
        <div class="filter-group">
            <label for="<%= ddlToaNha.ClientID %>">Tòa nhà</label>
            <asp:DropDownList ID="ddlToaNha" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>
        <div class="filter-group">
            <label for="<%= ddlTrangThai.ClientID %>">Trạng thái</label>
            <asp:DropDownList ID="ddlTrangThai" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>
        <div class="filter-group">
            <asp:Button ID="btnSearch" runat="server" Text="Tìm kiếm" CssClass="btn-search" OnClick="btnSearch_Click" />
        </div>
    </div>

    <!-- Repeater hiển thị danh sách phòng -->
    <asp:Repeater ID="rptPhong" runat="server">
        <HeaderTemplate><div class="room-grid"></HeaderTemplate>
        <ItemTemplate>
            <div class="room-card">
                <img class="room-image" src='../Images/<%# Eval("HinhAnh") %>' alt='Ảnh phòng <%# Eval("TenPhong") %>' />
                <div class="room-info">
                    <h3 class="room-name"><%# Eval("TenPhong") %> (<%# Eval("TenToa") %>)</h3>
                    <div class="room-details">
                        <p><i class="fas fa-users"></i> Sức chứa: <strong><%# Eval("DangSuDung") %> / <%# Eval("SucChua") %></strong></p>
                        <p><i class="fas fa-dollar-sign"></i> Giá: <strong><%# string.Format("{0:N0} VNĐ/tháng", Eval("GiaPhong")) %></strong></p>
                        <p><i class="fas fa-check-circle"></i> Trạng thái:
                            <span class="room-status" data-status='<%# Eval("TrangThai") %>'><%# Eval("TrangThai") %></span>
                        </p>
                    </div>
                </div>
            </div>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>

    <!-- Panel hiển thị khi không có dữ liệu -->
    <asp:Panel ID="pnlNoRooms" runat="server" Visible="false" CssClass="no-data-panel">
        <p>Không tìm thấy phòng nào phù hợp với tiêu chí.</p>
    </asp:Panel>

    <!-- 🔹 DỊCH VỤ / TIỆN ÍCH -->
    <section class="services-section">
        <div class="section-title">
            <h2>Tiện ích ký túc xá</h2>
            <p>Trải nghiệm cuộc sống sinh viên với đầy đủ tiện nghi, giúp bạn học tập và sinh hoạt thoải mái nhất.</p>
        </div>
        <div class="services-grid">
            <div class="service-card">
                <div class="icon"><i class="fas fa-wifi"></i></div>
                <h3>Internet tốc độ cao</h3>
                <p>Kết nối nhanh chóng, ổn định phục vụ học tập và giải trí.</p>
            </div>
            <div class="service-card">
                <div class="icon"><i class="fas fa-shield-alt"></i></div>
                <h3>An ninh 24/7</h3>
                <p>Bảo vệ chuyên nghiệp, hệ thống camera đảm bảo an toàn tuyệt đối.</p>
            </div>
            <div class="service-card">
                <div class="icon"><i class="fas fa-utensils"></i></div>
                <h3>Căng tin tiện lợi</h3>
                <p>Phục vụ các món ăn phong phú, đảm bảo vệ sinh và giá cả hợp lý.</p>
            </div>
            <div class="service-card">
                <div class="icon"><i class="fas fa-broom"></i></div>
                <h3>Vệ sinh định kỳ</h3>
                <p>Không gian sạch sẽ, thoáng mát giúp bạn yên tâm sinh hoạt.</p>
            </div>
        </div>
    </section>

    <!-- 🔹 CALL TO ACTION -->
    <section class="cta-section">
        <h2>Bạn đã sẵn sàng đăng ký phòng?</h2>
        <p>Hãy nhanh tay chọn cho mình căn phòng phù hợp và trải nghiệm cuộc sống sinh viên tuyệt vời.</p>
        <a href="/Code/DangKyPhong.aspx" class="cta-button">Đăng ký ngay</a>
    </section>

</asp:Content>
