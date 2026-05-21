using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace laptrinhwin
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
        }

        


        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Validate dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Truy vấn kiểm tra tài khoản trong DB (Chống tấn công SQL Injection bằng Parameter)
            string query = "SELECT * FROM TaiKhoan WHERE Username = @user AND Password = @pass";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@user", txtUsername.Text.Trim()),
                new SqlParameter("@pass", txtPassword.Text.Trim())
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, p);

            // 3. Xử lý kết quả trả về
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Đăng nhập thành công! Chào mừng " + dt.Rows[0]["DisplayName"].ToString(), "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; // Đánh dấu trạng thái hợp lệ để FormMain mở ra
                this.Close();
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
