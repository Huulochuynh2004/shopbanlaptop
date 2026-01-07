using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using LaptopShop.Data;
using LaptopShop.Utils;

namespace LaptopShop.Forms
{
    public class frmHoaDon : Form
    {
        ComboBox cbLaptop, cbPayment;
        NumericUpDown numSL, numDiscount;
        Button btnAdd, btnThanhToan;
        DataGridView dgv;
        PictureBox picQR;

        Label lblTamTinh, lblThanhToan, lblTongDoanhThu;
        Panel panelInput, panelGrid, panelBottom;

        DataTable cart;
        int lastMaHD = -1;

        public frmHoaDon()
        {
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10);

            InitInput();
            InitGrid();
            InitCart();
            InitBottom();

            Controls.Add(panelGrid);
            Controls.Add(panelBottom);
            Controls.Add(panelInput);

            LoadLaptop();
            LoadTongDoanhThu();
        }

        // ================= INPUT =================
        void InitInput()
        {
            panelInput = new Panel { Dock = DockStyle.Top, Height = 140, BackColor = Color.White };

            panelInput.Controls.Add(new Label { Text = "Laptop", Left = 30, Top = 20 });
            cbLaptop = new ComboBox { Left = 130, Top = 15, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };

            panelInput.Controls.Add(new Label { Text = "Số lượng", Left = 30, Top = 55 });
            numSL = new NumericUpDown { Left = 130, Top = 50, Width = 260, Minimum = 1, Maximum = 100, Value = 1 };

            btnAdd = new Button
            {
                Text = "➕ Thêm vào hóa đơn",
                Left = 130,
                Top = 90,
                Width = 260,
                Height = 34,
                BackColor = Color.FromArgb(25, 135, 84),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += AddToCart;

            panelInput.Controls.AddRange(new Control[] { cbLaptop, numSL, btnAdd });
        }

        // ================= GRID =================
        void InitGrid()
        {
            panelGrid = new Panel { Dock = DockStyle.Fill };

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            dgv.CellEndEdit += Dgv_CellEndEdit;
            dgv.CellClick += Dgv_CellClick;

            panelGrid.Controls.Add(dgv);
        }

        // ================= CART =================
        void InitCart()
        {
            cart = new DataTable();
            cart.Columns.Add("MaLaptop", typeof(int));
            cart.Columns.Add("TenLaptop", typeof(string));
            cart.Columns.Add("SoLuong", typeof(int));
            cart.Columns.Add("DonGia", typeof(decimal));
            cart.Columns.Add("ThanhTien", typeof(decimal));

            dgv.AutoGenerateColumns = false;
            dgv.DataSource = cart;

            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenLaptop", HeaderText = "Tên Laptop", ReadOnly = true });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuong", HeaderText = "Số lượng" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DonGia", HeaderText = "Đơn giá", ReadOnly = true, DefaultCellStyle = { Format = "N0" } });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThanhTien", HeaderText = "Thành tiền", ReadOnly = true, DefaultCellStyle = { Format = "N0" } });

            dgv.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colDelete",
                Text = "❌",
                UseColumnTextForButtonValue = true,
                Width = 50
            });

            dgv.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
        }

        // ================= GRID EVENT =================
        void Dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgv.Columns[e.ColumnIndex].DataPropertyName != "SoLuong") return;

            int sl = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Value);
            decimal gia = Convert.ToDecimal(cart.Rows[e.RowIndex]["DonGia"]);

            if (sl <= 0)
                cart.Rows.RemoveAt(e.RowIndex);
            else
                cart.Rows[e.RowIndex]["ThanhTien"] = sl * gia;

            TinhTien();
        }

        void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgv.Columns[e.ColumnIndex].Name == "colDelete")
            {
                cart.Rows.RemoveAt(e.RowIndex);
                TinhTien();
            }
        }

        // ================= BOTTOM =================
        void InitBottom()
        {
            panelBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 140,
                BackColor = Color.WhiteSmoke
            };

            TableLayoutPanel tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 9
            };

            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15)); // Tạm tính
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70)); // Giảm %
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80)); // num %
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120)); // payment
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120)); // qr
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15)); // thanh toán
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150)); // nút
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15)); // trống
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20)); // doanh thu

            lblTamTinh = CreateFooterLabel("Tạm tính: 0 ₫");

            Label lblGiam = new Label
            {
                Text = "Giảm (%)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            };

            numDiscount = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                Dock = DockStyle.Fill
            };
            numDiscount.ValueChanged += (s, e) => TinhTien();

            cbPayment = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbPayment.Items.AddRange(new string[] { "Tiền mặt", "Chuyển khoản", "QR ngân hàng", "Momo" });
            cbPayment.SelectedIndex = 0;

            picQR = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            lblThanhToan = CreateFooterLabel("THANH TOÁN: 0 ₫");
            lblThanhToan.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblThanhToan.ForeColor = Color.DarkRed;

            btnThanhToan = new Button
            {
                Text = "THANH TOÁN",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.Click += ThanhToanPOS;

            lblTongDoanhThu = CreateFooterLabel("Tổng doanh thu: 0 ₫");
            lblTongDoanhThu.TextAlign = ContentAlignment.MiddleRight;

            tbl.Controls.Add(lblTamTinh, 0, 0);
            tbl.Controls.Add(lblGiam, 1, 0);
            tbl.Controls.Add(numDiscount, 2, 0);
            tbl.Controls.Add(cbPayment, 3, 0);
            tbl.Controls.Add(picQR, 4, 0);
            tbl.Controls.Add(lblThanhToan, 5, 0);
            tbl.Controls.Add(btnThanhToan, 6, 0);
            tbl.Controls.Add(new Label(), 7, 0);
            tbl.Controls.Add(lblTongDoanhThu, 8, 0);

            panelBottom.Controls.Add(tbl);
        }


        // ================= LOGIC =================
        void LoadLaptop()
        {
            using (var c = Database.GetConnection())
            {
                var da = new SqlDataAdapter("SELECT MaLaptop, TenLaptop, Gia FROM Laptop", c);
                var dt = new DataTable();
                da.Fill(dt);

                cbLaptop.DataSource = dt;
                cbLaptop.DisplayMember = "TenLaptop";
                cbLaptop.ValueMember = "MaLaptop";
            }
        }

        void AddToCart(object s, EventArgs e)
        {
            DataRowView r = (DataRowView)cbLaptop.SelectedItem;
            int ma = (int)r["MaLaptop"];
            string ten = r["TenLaptop"].ToString();
            decimal gia = (decimal)r["Gia"];
            int sl = (int)numSL.Value;

            foreach (DataRow row in cart.Rows)
            {
                if ((int)row["MaLaptop"] == ma)
                {
                    row["SoLuong"] = (int)row["SoLuong"] + sl;
                    row["ThanhTien"] = (int)row["SoLuong"] * gia;
                    TinhTien();
                    return;
                }
            }

            cart.Rows.Add(ma, ten, sl, gia, gia * sl);
            TinhTien();
        }

        void TinhTien()
        {
            decimal tong = 0;
            foreach (DataRow r in cart.Rows) tong += (decimal)r["ThanhTien"];
            decimal thanhToan = tong - tong * numDiscount.Value / 100;

            lblTamTinh.Text = $"Tạm tính: {tong:N0} ₫";
            lblThanhToan.Text = $"THANH TOÁN: {thanhToan:N0} ₫";
        }

        void ThanhToanPOS(object s, EventArgs e)
        {
            if (cart.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!");
                return;
            }

            // 🔥 nhập khách
            var frmKH = new frmNhapKhachHang();
            if (frmKH.ShowDialog() != DialogResult.OK)
                return;

            using (var c = Database.GetConnection())
            {
                c.Open();
                var tran = c.BeginTransaction();

                try
                {
                    decimal tong = 0;
                    foreach (DataRow r in cart.Rows)
                        tong += (decimal)r["ThanhTien"];

                    decimal thanhToan = tong - tong * numDiscount.Value / 100;

                    var cmdHD = new SqlCommand(
                        @"INSERT INTO HoaDon(NgayLap, TongTien, MaKH)
                  OUTPUT INSERTED.MaHD
                  VALUES(GETDATE(), @t, @makh)", c, tran);

                    cmdHD.Parameters.AddWithValue("@t", thanhToan);
                    cmdHD.Parameters.AddWithValue("@makh", frmKH.MaKH);

                    lastMaHD = (int)cmdHD.ExecuteScalar();

                    foreach (DataRow r in cart.Rows)
                    {
                        var cmdCT = new SqlCommand(
                            @"INSERT INTO HoaDonCT(MaHD, MaLaptop, SoLuong, DonGia)
                      VALUES(@hd,@lap,@sl,@gia)", c, tran);

                        cmdCT.Parameters.AddWithValue("@hd", lastMaHD);
                        cmdCT.Parameters.AddWithValue("@lap", r["MaLaptop"]);
                        cmdCT.Parameters.AddWithValue("@sl", r["SoLuong"]);
                        cmdCT.Parameters.AddWithValue("@gia", r["DonGia"]);
                        cmdCT.ExecuteNonQuery();

                        var cmdKho = new SqlCommand(
                            @"UPDATE Laptop
                      SET SoLuong = SoLuong - @sl
                      WHERE MaLaptop=@id AND SoLuong>=@sl", c, tran);

                        cmdKho.Parameters.AddWithValue("@sl", r["SoLuong"]);
                        cmdKho.Parameters.AddWithValue("@id", r["MaLaptop"]);

                        if (cmdKho.ExecuteNonQuery() == 0)
                            throw new Exception("Không đủ hàng trong kho!");
                    }

                    tran.Commit();

                    InvoicePrinter.PrintInvoice(
                        lastMaHD,
                        frmKH.TenKH,
                        frmKH.DienThoai,
                        cart.Copy(),
                        thanhToan,
                        cbPayment.Text
                    );

                    cart.Clear();
                    TinhTien();
                    LoadTongDoanhThu();

                    MessageBox.Show("Thanh toán thành công!");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        void LoadTongDoanhThu()
        {
            using (var c = Database.GetConnection())
            {
                c.Open();
                decimal tong = Convert.ToDecimal(
                    new SqlCommand("SELECT ISNULL(SUM(TongTien),0) FROM HoaDon", c).ExecuteScalar());
                lblTongDoanhThu.Text = $"Tổng doanh thu: {tong:N0} ₫";
            }
        }

        Label CreateFooterLabel(string text)
        {
            return new Label { Text = text, Dock = DockStyle.Fill, Padding = new Padding(10, 0, 10, 0) };
        }
    }
}
