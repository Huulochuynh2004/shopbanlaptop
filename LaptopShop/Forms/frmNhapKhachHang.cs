using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using LaptopShop.Data;

namespace LaptopShop.Forms
{
    public class frmNhapKhachHang : Form
    {
        TextBox txtTen, txtPhone;
        Button btnOK, btnCancel;

        public int MaKH { get; private set; }
        public string TenKH { get; private set; }
        public string DienThoai { get; private set; }

        public frmNhapKhachHang()
        {
            Text = "Thông tin khách hàng";
            Width = 360;
            Height = 220;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label lblTen = new Label { Text = "Tên khách:", Left = 20, Top = 20 };
            txtTen = new TextBox { Left = 120, Top = 18, Width = 200 };

            Label lblPhone = new Label { Text = "Điện thoại:", Left = 20, Top = 60 };
            txtPhone = new TextBox { Left = 120, Top = 58, Width = 200 };

            btnOK = new Button
            {
                Text = "Xác nhận",
                Left = 120,
                Top = 110,
                Width = 90,
                BackColor = Color.FromArgb(25, 135, 84),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += BtnOK_Click;

            btnCancel = new Button
            {
                Text = "Hủy",
                Left = 230,
                Top = 110,
                Width = 90
            };
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[]
            {
                lblTen, txtTen,
                lblPhone, txtPhone,
                btnOK, btnCancel
            });
        }

        void BtnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            using (var c = Database.GetConnection())
            {
                c.Open();

                // 🔍 kiểm tra khách theo SĐT
                var cmdCheck = new SqlCommand(
                    "SELECT MaKH, TenKH FROM KhachHang WHERE DienThoai=@p", c);
                cmdCheck.Parameters.AddWithValue("@p", txtPhone.Text);

                var rd = cmdCheck.ExecuteReader();
                if (rd.Read())
                {
                    MaKH = (int)rd["MaKH"];
                    TenKH = rd["TenKH"].ToString();
                    DienThoai = txtPhone.Text;
                    rd.Close();
                }
                else
                {
                    rd.Close();

                    // ➕ thêm khách mới
                    var cmdAdd = new SqlCommand(
                        @"INSERT INTO KhachHang(TenKH, DienThoai)
                          OUTPUT INSERTED.MaKH
                          VALUES(@t, @p)", c);

                    cmdAdd.Parameters.AddWithValue("@t", txtTen.Text);
                    cmdAdd.Parameters.AddWithValue("@p", txtPhone.Text);

                    MaKH = (int)cmdAdd.ExecuteScalar();
                    TenKH = txtTen.Text;
                    DienThoai = txtPhone.Text;
                }
            }

            DialogResult = DialogResult.OK;
        }
    }
}
