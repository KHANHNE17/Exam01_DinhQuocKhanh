using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Exam01_DinhQuocKhanh.Models
{
    public class DiaDiemDAO : DataProvider
    {
        public List<DiaDiem> getAll()
        {
            List<DiaDiem> ds = new List<DiaDiem>();
            // Sử dụng using để đảm bảo kết nối luôn được đóng sau khi dùng xong
            using (SqlConnection conn = getConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("select * from diadiem", conn);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        ds.Add(new DiaDiem
                        {
                            // Ép kiểu trực tiếp sẽ an toàn hơn parse string
                            MDD = Convert.ToInt32(rd["mdd"]),
                            TenDiaDiem = rd["tendiadiem"].ToString()
                        });
                    }
                }
            }
            return ds;
        }
    }
}