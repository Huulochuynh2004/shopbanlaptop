using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using LaptopShop.Data;

namespace LaptopShop.Forms
{
    public class frmTonKho : Form
    {
        DataGridView dgv;
        TextBox txtSearch;
        Button btnNhapKho;
        NumericUpDown numNhap;
        Panel panelGrid;   // 🔥 PANEL TRUNG GIAN

        public frmTonKho()
        {
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10);
            AutoScroll = true; // 🔥 BẮT BUỘC

            InitTop();
            InitGrid();
            LoadData();
        }

        // ================= TOP =================
        void InitTop()
        {
            Panel top = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.White
            };

            Label lbl = new Label
            {
                Text = "📦 QUẢN LÝ TỒN KHO",
                Dock = DockStyle.Left,
                Width = 300,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Padding = new Padding(20, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft
            };

            txtSearch = new TextBox
            {
                Left = 320,
                Top = 20,
                Width = 260,
                ForeColor = Color.Gray,
                Text = "🔍 Tìm laptop..."
            };

            txtSearch.GotFocus += (s, e) =>
            {
                if (txtSearch.Text == "🔍 Tìm laptop...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }
            };

            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "🔍 Tìm laptop...";
                    txtSearch.ForeColor = Color.Gray;
                    LoadData();
                }
            };

            txtSearch.TextChanged += (s, e) =>
            {
                if (txtSearch.Text == "🔍 Tìm laptop...") return;
                LoadData(txtSearch.Text.Trim());
            };

            numNhap = new NumericUpDown
            {
                Left = 600,
                Top = 20,
                Width = 80,
                Minimum = 1,
                Maximum = 1000,
                Value = 1
            };

            btnNhapKho = new Button
            {
                Text = "➕ Nhập kho",
                Left = 690,
                Top = 18,
                Width = 120,
                Height = 34,
                BackColor = Color.FromArgb(25, 135, 84),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnNhapKho.FlatAppearance.BorderSize = 0;
            btnNhapKho.Click += NhapKho;

            top.Controls.AddRange(new Control[] { lbl, txtSearch, numNhap, btnNhapKho });
            Controls.Add(top);
        }

        // ================= GRID =================
        void InitGrid()
        {
            panelGrid = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true
            };

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ScrollBars = ScrollBars.Both
            };

            dgv.CellFormatting += Dgv_CellFormatting;

            panelGrid.Controls.Add(dgv);
            Controls.Add(panelGrid);
        }

        // ================= LOAD DATA =================
        void LoadData(string keyword = "")
        {
            using (var c = Database.GetConnection())
            {
                var da = new SqlDataAdapter(@"
                    SELECT 
                        l.MaLaptop,
                        l.TenLaptop,
                        ISNULL(h.TenHang, N'Chưa phân loại') AS TenHang,
                        l.Gia,
                        l.SoLuong
                    FROM Laptop l
                    LEFT JOIN Hang h ON l.MaHang = h.MaHang
                    WHERE (@k = '' OR l.TenLaptop LIKE '%' + @k + '%')
                    ORDER BY l.TenLaptop", c);

                da.SelectCommand.Parameters.AddWithValue("@k", keyword);

                var dt = new DataTable();
                da.Fill(dt);

                dgv.DataSource = dt;
                dgv.Columns["MaLaptop"].Visible = false;
                dgv.Columns["Gia"].DefaultCellStyle.Format = "N0";
                dgv.DefaultCellStyle.FormatProvider =
                    CultureInfo.GetCultureInfo("vi-VN");
            }
        }

        // ================= NHẬP KHO =================
        void NhapKho(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn laptop!");
                return;
            }

            int maLaptop = Convert.ToInt32(dgv.CurrentRow.Cells["MaLaptop"].Value);
            int soLuongNhap = (int)numNhap.Value;

            using (var c = Database.GetConnection())
            {
                c.Open();
                var cmd = new SqlCommand(
                    "UPDATE Laptop SET SoLuong = SoLuong + @sl WHERE MaLaptop = @id", c);
                cmd.Parameters.AddWithValue("@sl", soLuongNhap);
                cmd.Parameters.AddWithValue("@id", maLaptop);
                cmd.ExecuteNonQuery();
            }

            LoadData(txtSearch.Text == "🔍 Tìm laptop..." ? "" : txtSearch.Text.Trim());
            MessageBox.Show("Nhập kho thành công!");
        }

        // ================= FORMAT =================
        void Dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].Name == "SoLuong" && e.Value != null)
            {
                int sl = Convert.ToInt32(e.Value);
                if (sl <= 5)
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 243, 205);
            }
        }
    }
}
