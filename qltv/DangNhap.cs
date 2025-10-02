using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace qltv
{
    public partial class Login : Form
    {
        Database db = new Database();

        public Login()
        {
            InitializeComponent();
        }



        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private Boolean checkLogin()
        {
            String username = usernameTxt.Text.Trim();
            String password = passwordTxt.Text.Trim();
            String sql = "select * from users where username = '" + username + "' and passwords = '" + password + "'";
            return db.check(sql);
        }



        private void showBtn_CheckedChanged(object sender, EventArgs e)
        {
            if (showBtn.Checked)
            {
                passwordTxt.PasswordChar = '\0';
            }
            else
            {
                passwordTxt.PasswordChar = '*';
            }
        }

        private void loginBtn_Click_1(object sender, EventArgs e)
        {
            if (checkLogin())
            {
                MessageBox.Show("Đăng nhập thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
