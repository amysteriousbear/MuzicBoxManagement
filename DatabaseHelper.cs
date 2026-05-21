using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace laptrinhwin
{
    public static class DatabaseHelper
    {
        // CHÚ Ý: Nếu SQL Server của cậu dùng bản Express, hãy sửa thành: @"Data Source=.\SQLEXPRESS;Initial Catalog=KaraokeDB;Integrated Security=True;"
        private static string connectionString = @"Data Source=.;Initial Catalog=KaraokeDB;Integrated Security=True;";

        // Hàm thực thi truy vấn lấy dữ liệu về (SELECT) trả về DataTable nạp vào DataGridView
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable data = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(data);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối truy vấn DB: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return data;
        }

        // Hàm thực thi thêm, sửa, xóa (INSERT, UPDATE, DELETE)
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi lệnh DB: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return rowsAffected;
        }
    }
}