<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DangNhapDangKy.aspx.cs" Inherits="QuanLyKyTucXa.Code.DangNhapDangKy" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Chào mừng đến KTX</title>
    <link href="../Css/auth.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="auth-container">
            <div class="auth-image-side">
                <div>
                    <h2>DUY TAN UNIVERSITY</h2>
                    <h2>Ký Túc Xá</h2>
                    <p>Ngôi nhà thứ hai của sinh viên.</p>
                </div>
            </div>
            <div class="auth-form-side">
                <div class="auth-tabs">
                    <button type="button" id="tabLogin" class="tab-link active" onclick="switchTab('login')">Đăng nhập</button>
                    <button type="button" id="tabRegister" class="tab-link" onclick="switchTab('register')">Đăng ký</button>
                </div>
                <div id="loginPanel" class="form-panel active">
                    <div class="form-group">
                        <label for="<%=txtTenDangNhap.ClientID%>">Tên đăng nhập</label>
                        <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label for="<%=txtMatKhau.ClientID%>">Mật khẩu</label>
                        <asp:TextBox ID="txtMatKhau" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                    </div>
                    <asp:Button ID="btnDangNhap" runat="server" Text="Đăng nhập" CssClass="btn-submit" OnClick="btnDangNhap_Click" />
                    <asp:Label ID="lblThongBaoLogin" runat="server" CssClass="auth-message error"></asp:Label>
                </div>
                <div id="registerPanel" class="form-panel">
                    <div class="form-group">
                        <label for="<%=txtHoTenDK.ClientID%>">Họ và tên</label>
                        <asp:TextBox ID="txtHoTenDK" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label for="<%=txtTenDangNhapDK.ClientID%>">Tên đăng nhập</label>
                        <asp:TextBox ID="txtTenDangNhapDK" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label for="<%=txtEmailDK.ClientID%>">Email</label>
                        <asp:TextBox ID="txtEmailDK" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label for="<%=txtMatKhauDK.ClientID%>">Mật khẩu</label>
                        <asp:TextBox ID="txtMatKhauDK" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                    </div>
                     <div class="form-group">
                        <label for="<%=txtXacNhanMK.ClientID%>">Xác nhận mật khẩu</label>
                        <asp:TextBox ID="txtXacNhanMK" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                    </div>
                    <asp:Button ID="btnDangKy" runat="server" Text="Tạo tài khoản" CssClass="btn-submit" OnClick="btnDangKy_Click" />
                    <asp:Label ID="lblThongBaoRegister" runat="server" CssClass="auth-message"></asp:Label>
                </div>
            </div>
        </div>
    </form>
    <script type="text/javascript">
        function switchTab(tabName) {
            const panels = document.querySelectorAll('.form-panel');
            const tabs = document.querySelectorAll('.tab-link');
            panels.forEach(p => p.classList.remove('active'));
            tabs.forEach(t => t.classList.remove('active'));
            document.getElementById(tabName + 'Panel').classList.add('active');
            document.getElementById('tab' + tabName.charAt(0).toUpperCase() + tabName.slice(1)).classList.add('active');
        }
    </script>
</body>
</html>