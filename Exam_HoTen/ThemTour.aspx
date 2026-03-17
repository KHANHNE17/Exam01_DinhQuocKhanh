<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ThemTour.aspx.cs" Inherits="Exam01_DinhQuocKhanh.ThemTour" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h2 class="alert alert-info">THÊM MỚI TOUR</h2>
    <div class="form-horizontal">
        <div class="form-group row">
            <label class="col-sm-2 col-form-label">Địa điểm</label>
            <div class="col-sm-10">
                <asp:DropDownList ID="ddlDiaDiem" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>
        </div>
        <div class="form-group row">
            <label class="col-sm-2 col-form-label">Tên tour</label>
            <div class="col-sm-10">
                <asp:TextBox ID="txtTenTour" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTen" runat="server" ControlToValidate="txtTenTour" 
                    ErrorMessage="Tên tour không được rỗng" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>
        </div>
        <div class="form-group row">
            <label class="col-sm-2 col-form-label">Chương trình</label>
            <div class="col-sm-10">
                <asp:TextBox ID="txtChuongTrinh" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
            </div>
        </div>
        <div class="form-group row">
            <label class="col-sm-2 col-form-label">Số ngày</label>
            <div class="col-sm-4">
                <asp:TextBox ID="txtSoNgay" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvSoNgay" runat="server" ControlToValidate="txtSoNgay" 
                    ErrorMessage="Số ngày không được rỗng" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                <asp:CompareValidator ID="cvSoNgay" runat="server" ControlToValidate="txtSoNgay" 
                    Operator="GreaterThanEqual" ValueToCompare="0" Type="Integer" 
                    ErrorMessage="Số ngày phải là số >= 0" ForeColor="Red" Display="Dynamic"></asp:CompareValidator>
            </div>
            <label class="col-sm-2 col-form-label">Đơn giá</label>
            <div class="col-sm-4">
                <asp:TextBox ID="txtDonGia" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvDonGia" runat="server" ControlToValidate="txtDonGia" 
                    ErrorMessage="Đơn giá không được rỗng" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                <asp:CompareValidator ID="cvDonGia" runat="server" ControlToValidate="txtDonGia" 
                    Operator="GreaterThanEqual" ValueToCompare="0" Type="Double" 
                    ErrorMessage="Đơn giá phải là số >= 0" ForeColor="Red" Display="Dynamic"></asp:CompareValidator>
            </div>
        </div>
        <div class="form-group row">
            <label class="col-sm-2 col-form-label">Hình đại diện</label>
            <div class="col-sm-10">
                <asp:FileUpload ID="fuHinh" runat="server" CssClass="form-control-file" />
            </div>
        </div>
        <div class="form-group row">
            <div class="col-sm-10 offset-sm-2">
                <asp:Button ID="btnThem" runat="server" Text="Thêm" CssClass="btn btn-primary" OnClick="btnThem_Click" />
                <asp:Label ID="lblThongBao" runat="server" CssClass="ml-3"></asp:Label>
            </div>
        </div>
    </div>
</asp:Content>