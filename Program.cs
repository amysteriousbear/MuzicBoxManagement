using System;
using System.Windows.Forms;

namespace laptrinhwin
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            FormLogin login = new FormLogin();
            if (login.ShowDialog() == DialogResult.OK)
            {
                // Đăng nhập thành công mới kích hoạt luồng trang chủ
                Application.Run(new frmMain());
            }
            else
            {
                Application.Exit();
            }
        }
    }
}