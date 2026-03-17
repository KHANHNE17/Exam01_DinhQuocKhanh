using System;
using System.Collections.Generic;
using System.Configuration; 
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Exam01_DinhQuocKhanh.Models
{
    public class DataProvider
    {
        public SqlConnection getConnection()
        {
          
            string strCon = ConfigurationManager.ConnectionStrings["QlTourDBConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(strCon);
            return conn;
        }
    }
}