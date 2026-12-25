using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace CurrencyConverter
{
    public partial class LoginForm : Form
 
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
    int nLeftRect, int nTopRect,
    int nRightRect, int nBottomRect,
    int nWidthEllipse, int nHeightEllipse);
        public LoginForm()
        {
            InitializeComponent();
            btnLogin.Region = Region.FromHrgn(
    CreateRoundRectRgn(0, 0, btnLogin.Width, btnLogin.Height, 15, 15));
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "Admin" && password == "123")
            {
                MainForm mainForm = new MainForm();

                this.Hide();

                mainForm.FormClosed += (s, args) =>
                {
                    this.txtPassword.Clear();
                    this.Show();
                };

                mainForm.Show();
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
 
        
    }
}
