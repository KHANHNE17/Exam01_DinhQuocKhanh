using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Data;

namespace Exam01_DinhQuocKhanh.Models
{
    public class TourDAO : DataProvider
    {
        // Hàm dùng chung để tạo đối tượng Tour từ SqlDataReader
        // Sử dụng toán tử as và kiểm tra DBNull để tránh lỗi hệ thống
        private Tour MapTour(SqlDataReader rd)
        {
            return new Tour
            {
                MaTour = rd["matour"] != DBNull.Value ? Convert.ToInt32(rd["matour"]) : 0,
                TenTour = rd["tentour"] != DBNull.Value ? rd["tentour"].ToString() : "",
                ChuongTrinh = rd["chuongtrinh"] != DBNull.Value ? rd["chuongtrinh"].ToString() : "",
                SoNgay = rd["songay"] != DBNull.Value ? Convert.ToInt32(rd["songay"]) : 0,
                // Ép kiểu Double cho Đơn giá để phù hợp với các cột dữ liệu Money/Float trong SQL
                Dongia = rd["dongia"] != DBNull.Value ? Convert.ToDouble(rd["dongia"]) : 0,
                MDD = rd["mdd"] != DBNull.Value ? Convert.ToInt32(rd["mdd"]) : 0,
                Hinh = rd["hinh"] != DBNull.Value ? rd["hinh"].ToString() : "no-image.jpg"
            };
        }

        public List<Tour> getAll()
        {
            List<Tour> ds = new List<Tour>();
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Tour";
                SqlCommand cmd = new SqlCommand(sql, conn);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        ds.Add(MapTour(rd));
                    }
                }
            }
            return ds;
        }

        public List<Tour> getTheoTen(string tentour)
        {
            List<Tour> ds = new List<Tour>();
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                // Tìm kiếm gần đúng với LIKE
                string sql = "SELECT * FROM Tour WHERE tentour LIKE @tentour";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tentour", "%" + tentour + "%");
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        ds.Add(MapTour(rd));
                    }
                }
            }
            return ds;
        }

        public int Update(Tour item)
        {
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                // Chỉ cập nhật Đơn giá và Số ngày theo yêu cầu nghiệp vụ quản trị
                string sql = "UPDATE Tour SET dongia=@dongia, songay=@songay WHERE matour=@matour";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@matour", item.MaTour);
                cmd.Parameters.AddWithValue("@dongia", item.Dongia);
                cmd.Parameters.AddWithValue("@songay", item.SoNgay);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(int maTour)
        {
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Tour WHERE matour=@matour";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@matour", maTour);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Insert(Tour item)
        {
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                // Chèn mới đầy đủ các trường thông tin tour
                string sql = "INSERT INTO Tour(tentour, chuongtrinh, songay, dongia, mdd, hinh) " +
                             "VALUES(@tentour, @chuongtrinh, @songay, @dongia, @mdd, @hinh)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tentour", item.TenTour ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@chuongtrinh", item.ChuongTrinh ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@songay", item.SoNgay);
                cmd.Parameters.AddWithValue("@dongia", item.Dongia);
                cmd.Parameters.AddWithValue("@mdd", item.MDD);
                cmd.Parameters.AddWithValue("@hinh", item.Hinh ?? "no-image.jpg");
                return cmd.ExecuteNonQuery();
            }
        }
    }
}