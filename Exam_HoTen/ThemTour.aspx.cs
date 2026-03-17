using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Exam01_DinhQuocKhanh.Models;

namespace Exam01_DinhQuocKhanh
{
    public partial class ThemTour : System.Web.UI.Page
    {
        TourDAO tourDao = new TourDAO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDiaDiem();
            }
        }

        private void LoadDiaDiem()
        {
            try
            {
                string strCon = ConfigurationManager.ConnectionStrings["QlTourDBConnectionString"].ConnectionString;

                using (SqlConnection con = new SqlConnection(strCon))
                {
                    // Chú ý: SELECT mdd, tendiadiem FROM diadiem
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM diadiem", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlDiaDiem.DataSource = dt;

                    // SỬA Ở ĐÂY: Phải là "tendiadiem" và "mdd" (viết thường giống trong file DiaDiemDAO của bạn)
                    ddlDiaDiem.DataTextField = "tendiadiem";
                    ddlDiaDiem.DataValueField = "mdd";

                    ddlDiaDiem.DataBind();

                    // Thêm một dòng mặc định cho đẹp
                    ddlDiaDiem.Items.Insert(0, new ListItem("-- Chọn địa điểm --", "0"));
                }
            }
            catch (Exception ex)
            {
                lblThongBao.Text = "Lỗi nạp địa điểm: " + ex.Message;
                lblThongBao.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra đã chọn địa điểm chưa
                if (ddlDiaDiem.SelectedValue == "0")
                {
                    lblThongBao.Text = "Vui lòng chọn địa điểm!";
                    return;
                }

                // 2. Xử lý file ảnh
                string tenHinh = "no-image.jpg";
                if (fuHinh.HasFile)
                {
                    tenHinh = fuHinh.FileName;
                    string path = Server.MapPath("~/Hinh_Tour/") + tenHinh;
                    fuHinh.SaveAs(path);
                }

                // 3. Tạo đối tượng Tour (Dùng đúng các thuộc tính trong lớp Tour.cs)
                Tour moi = new Tour();
                moi.TenTour = txtTenTour.Text.Trim();
                moi.ChuongTrinh = txtChuongTrinh.Text.Trim();

                // Ép kiểu an toàn
                moi.SoNgay = int.Parse(txtSoNgay.Text);
                moi.Dongia = double.Parse(txtDonGia.Text);
                moi.MDD = int.Parse(ddlDiaDiem.SelectedValue);
                moi.Hinh = tenHinh;

                // 4. Gọi hàm Insert
                int ketQua = tourDao.Insert(moi);

                if (ketQua > 0)
                {
                    lblThongBao.Text = "Thêm mới tour thành công!";
                    lblThongBao.ForeColor = System.Drawing.Color.Blue;
                    LamTrongForm();
                }
                else
                {
                    lblThongBao.Text = "Thêm mới thất bại!";
                    lblThongBao.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblThongBao.Text = "Lỗi dữ liệu: " + ex.Message;
                lblThongBao.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void LamTrongForm()
        {
            txtTenTour.Text = "";
            txtChuongTrinh.Text = "";
            txtSoNgay.Text = "";
            txtDonGia.Text = "";
            ddlDiaDiem.SelectedIndex = 0;
            txtTenTour.Focus();
        }
    }
}