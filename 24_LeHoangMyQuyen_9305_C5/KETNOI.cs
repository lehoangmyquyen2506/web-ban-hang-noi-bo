using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _24_LeHoangMyQuyen_9305_C5
{
    class KETNOI
    {
        private string connectString = "Data Source=QQ; Initial Catalog = QLBH; User = sa; Password=123456";
        //private string connectString = "Data Source=QQ\\SQLEXPRESS; Initial Catalog=QLBH;Integrated Security=True";
        //public SqlConnection getconnect()
        //{
        //    SqlConnection conn = new SqlConnection(connectString);
        //    conn.Open();
        //    return conn;
        //    MessageBox.Show("ok rầu");
        //}

        public int ExcuteNonQuery(string query)
        {
            int data = 0;
            using (SqlConnection ketnoi = new SqlConnection(connectString))
            {
                ketnoi.Open();
                SqlCommand thucthi = new SqlCommand(query, ketnoi);
                data = thucthi.ExecuteNonQuery();
                ketnoi.Close();
            }
            return data;
        }

        public DataTable ExcuteQuery(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection ketnoi = new SqlConnection(connectString))
            {
                ketnoi.Open();
                SqlCommand thucthi = new SqlCommand(query, ketnoi);
                SqlDataAdapter laydulieu = new SqlDataAdapter(thucthi);
                laydulieu.Fill(dt);
                ketnoi.Close();
            }
            return dt;
        }
        public SqlConnection getconnect()
        {
            SqlConnection conn = new SqlConnection(connectString);
            try
            {
                conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối CSDL: " + ex.Message);
            }
            return conn;
        }

        // 🔹 Hàm SELECT: Trả về DataTable (giống Lay_DulieuBang)
        public DataTable Lay_DulieuBang(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu: " + ex.Message);
            }
            return dt;
        }

        // 🔹 Hàm thực thi INSERT, UPDATE, DELETE
        public int ThucThi(string sql)
        {
            int result = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    result = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực thi SQL: " + ex.Message);
            }
            return result;
        }

        // 🔹 Hàm SELECT có tham số (phòng SQL Injection)
        public DataTable Lay_DulieuBang(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu có tham số: " + ex.Message);
            }
            return dt;
        }

    }
}
