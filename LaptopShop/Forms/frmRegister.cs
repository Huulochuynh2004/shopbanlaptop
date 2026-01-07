using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using LaptopShop.Data;

namespace LaptopShop.Forms
{
    public class frmRegister : Form
    {
        TextBox txtUser = new TextBox()
        {
            Left = 130,
            Top = 40,
            Width = 200,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        TextBox txtPass = new TextBox()
        {
            Left = 130,
            Top = 80,
            Width = 200,
            PasswordChar = '*',
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        Button btnReg = new Button()
        {
            Left = 130,
            Top = 130,
            Width = 200,
            Height = 35,
            Text = "Đăng ký"
        };

        public frmRegister()
        {
            Text = "Đăng ký tài khoản";
            Width = 420;
            Height = 260;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScroll = true; // ⭐ FIX QUAN TRỌNG

            Controls.AddRange(new Control[]
            {
                new Label(){ Text="Username", Left=30, Top=40, AutoSize=true },
                new Label(){ Text="Password", Left=30, Top=80, AutoSize=true },
                txtUser,
                txtPass,
                btnReg
            });

            btnReg.Click += Register;
        }

        void Register(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Không được để trống");
                return;
            }

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlCommand check = new SqlCommand(
                    "SELECT COUNT(*) FROM NhanVien WHERE Username=@u", conn);
                check.Parameters.AddWithValue("@u", txtUser.Text);

                if ((int)check.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Username đã tồn tại");
                    return;
                }

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO NhanVien(Username,Password,Role) VALUES(@u,@p,'Staff')", conn);
                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đăng ký thành công");
            Close();
        }
    }
}
