using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Exam01_DinhQuocKhanh
{
    public partial class QTTour : System.Web.UI.Page
    {
        string strCon = ConfigurationManager.ConnectionStrings["QlTourDBConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadData();
        }

        private void LoadData(string tenTour = "")
        {
            using (SqlConnection con = new SqlConnection(strCon))
            {
                string sql = "SELECT * FROM Tour WHERE TenTour LIKE @Ten";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.SelectCommand.Parameters.AddWithValue("@Ten", "%" + tenTour + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvTour.DataSource = dt;
                gvTour.DataBind();
            }
        }

        protected void btnTraCuu_Click(object sender, EventArgs e)
        {
            LoadData(txtTenTour.Text.Trim());
        }

        protected void gvTour_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTour.PageIndex = e.NewPageIndex;
            LoadData(txtTenTour.Text.Trim());
        }

        // 1. XỬ LÝ XÓA
        protected void gvTour_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int maTour = Convert.ToInt32(gvTour.DataKeys[e.RowIndex].Value);
            using (SqlConnection con = new SqlConnection(strCon))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Tour WHERE MaTour = @Ma", con);
                cmd.Parameters.AddWithValue("@Ma", maTour);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData(txtTenTour.Text.Trim());
        }

        // 2. CHUYỂN SANG CHẾ ĐỘ SỬA
        protected void gvTour_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvTour.EditIndex = e.NewEditIndex;
            LoadData(txtTenTour.Text.Trim());
        }

        // 3. HỦY CHẾ ĐỘ SỬA
        protected void gvTour_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTour.EditIndex = -1;
            LoadData(txtTenTour.Text.Trim());
        }

        // 4. CẬP NHẬT DỮ LIỆU (Đơn giá & Số ngày)
        protected void gvTour_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int maTour = Convert.ToInt32(gvTour.DataKeys[e.RowIndex].Value);
            // Lấy giá trị từ các ô text tương ứng trên GridView
            string donGia = ((TextBox)gvTour.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            string soNgay = ((TextBox)gvTour.Rows[e.RowIndex].Cells[3].Controls[0]).Text;

            using (SqlConnection con = new SqlConnection(strCon))
            {
                string sql = "UPDATE Tour SET Dongia = @Gia, Songay = @Ngay WHERE MaTour = @Ma";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Gia", donGia);
                cmd.Parameters.AddWithValue("@Ngay", soNgay);
                cmd.Parameters.AddWithValue("@Ma", maTour);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            gvTour.EditIndex = -1;
            LoadData(txtTenTour.Text.Trim());
        }
    }
}