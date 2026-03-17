<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="QTTour.aspx.cs" Inherits="Exam01_DinhQuocKhanh.QTTour" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h2>QUẢN TRỊ TOUR</h2>
    <hr />
    <div class="row mb-3">
        <div class="col-md-8">
            Tên Tour: <asp:TextBox ID="txtTenTour" runat="server" CssClass="form-control d-inline-block" Width="200px"></asp:TextBox>
            <asp:Button ID="btnTraCuu" runat="server" Text="Tra cứu" CssClass="btn btn-info" OnClick="btnTraCuu_Click" />
        </div>
        <div class="col-md-4 text-right">
            <asp:HyperLink ID="hlThem" runat="server" NavigateUrl="~/ThemTour.aspx" CssClass="btn btn-primary">Thêm Tour Mới</asp:HyperLink>
        </div>
    </div>

    <asp:GridView ID="gvTour" runat="server" AutoGenerateColumns="False" 
        DataKeyNames="MaTour" AllowPaging="True" PageSize="5" 
        OnPageIndexChanging="gvTour_PageIndexChanging" 
        OnRowDeleting="gvTour_RowDeleting"
        OnRowEditing="gvTour_RowEditing" 
        OnRowUpdating="gvTour_RowUpdating" 
        OnRowCancelingEdit="gvTour_RowCancelingEdit"
        CssClass="table table-bordered text-center">
        <Columns>
            <asp:BoundField DataField="TenTour" HeaderText="Tên tour" ReadOnly="True" />
            <asp:TemplateField HeaderText="">
                <ItemTemplate>
                    <asp:Image ID="imgHinh" runat="server" ImageUrl='<%# "~/Hinh_Tour/" + Eval("Hinh") %>' Width="150px" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Dongia" HeaderText="Đơn giá" DataFormatString="{0:N0} đồng" />
            <asp:BoundField DataField="Songay" HeaderText="Số ngày" />
            <asp:TemplateField HeaderText="Chức năng">
                <ItemTemplate>
                    <asp:Button ID="btnSua" runat="server" CommandName="Edit" Text="Sửa" CssClass="btn btn-success" />
                    <asp:Button ID="btnXoa" runat="server" CommandName="Delete" Text="Xóa" CssClass="btn btn-danger" 
                        OnClientClick="return confirm('Bạn có chắc chắn muốn xóa tour này?');" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:Button ID="btnUpdate" runat="server" CommandName="Update" Text="Ghi" CssClass="btn btn-primary" />
                    <asp:Button ID="btnCancel" runat="server" CommandName="Cancel" Text="Không" CssClass="btn btn-secondary" />
                </EditItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <div class="alert alert-danger">Không có tour thỏa điều kiện</div>
        </EmptyDataTemplate>
    </asp:GridView>
</asp:Content>