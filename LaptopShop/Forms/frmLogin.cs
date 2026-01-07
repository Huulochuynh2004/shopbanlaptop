using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using LaptopShop.Data;

namespace LaptopShop.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        // ===== EVENT FORM LOAD (FIX CS1061) =====
        private void frmLogin_Load(object sender, EventArgs e)
        {
            // không cần code
        }

        // ===== EVENT LABEL CLICK (FIX CS1061) =====
        private void label1_Click(object sender, EventArgs e)
        {
            // không cần code
        }

        // ===== EVENT BUTTON LOGIN CLICK (FIX CS1061) =====
        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Role FROM NhanVien WHERE Username=@u AND Password=@p",
                    conn);

                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);

                object role = cmd.ExecuteScalar();

                if (role != null)
                {
                    this.Hide();
                    new frmMain(role.ToString()).Show();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu");
                }
            }
        }

        // ===== LINK REGISTER =====
        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new frmRegister().ShowDialog();
        }
    }
}
