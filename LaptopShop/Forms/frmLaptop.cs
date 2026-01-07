using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using LaptopShop.Data;

namespace LaptopShop.Forms
{
    public class frmLaptop : Form
    {
        private string role;
        private int currentId = -1;
        bool giaAsc = true, slAsc = true;

        DataGridView dgv;
        TextBox txtTen, txtGia, txtSL, txtMaHang, txtSearch;
        Button btnThem, btnSua, btnXoa, btnTim, btnAll, btnSortGia, btnSortSL, btnExport, btnClear;

        public frmLaptop(string userRole)
        {
            role = userRole;

            Text = "Quản lý Laptop";
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10);
            AutoScroll = true;

            // ================= DATAGRID =================
            dgv = new DataGridView()
            {
                Dock = DockStyle.Top,
                Height = 260,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.CellClick += Dgv_CellClick;
            dgv.CellDoubleClick += Dgv_CellClick;
            Controls.Add(dgv);

            // ================= INPUT =================
            int y = 280;
            AddLabel("Tên Laptop", 30, y); txtTen = AddTextBox(130, y);
            AddLabel("Giá", 30, y += 35); txtGia = AddTextBox(130, y);
            AddLabel("Số lượng (chỉ xem)", 30, y += 35); txtSL = AddTextBox(130, y);
            AddLabel("Mã hãng", 30, y += 35); txtMaHang = AddTextBox(130, y);
            AddLabel("Tìm tên", 30, y += 40); txtSearch = AddTextBox(130, y);

            // ================= BUTTON =================
            btnThem = NewButton("Thêm", 380, 280, Them);
            btnSua = NewButton("Sửa", 380, 320, Sua);
            btnXoa = NewButton("Xóa", 380, 360, Xoa);
            btnTim = NewButton("Tìm", 380, y, Tim);

            btnSortGia = NewButton("Giá ↑↓", 500, 280, SortGia);
            btnSortSL = NewButton("SL ↑↓", 500, 320, SortSL);
            btnExport = NewButton("Xuất CSV", 500, 360, ExportCSV);
            btnAll = NewButton("Xem tất cả", 500, y, (s, e) => LoadData());
            btnClear = NewButton("Làm mới", 380, y + 40, (s, e) => ResetForm());

            // ================= ROLE =================
            if (role != "Admin")
            {
                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
            }

            // ❌ KHÔNG CHO SỬA SỐ LƯỢNG Ở FORM LAPTOP
            txtSL.Enabled = false;

            LockInput(true);
            LoadData();
        }

        // ================= UI HELPER =================
        void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label() { Text = text, Left = x, Top = y + 4 });
        }

        TextBox AddTextBox(int x, int y)
        {
            var t = new TextBox() { Left = x, Top = y, Width = 220 };
            Controls.Add(t);
            return t;
        }

        Button NewButton(string text, int x, int y, EventHandler evt)
        {
            var b = new Button()
            {
                Text = text,
                Left = x,
                Top = y,
                Width = 100,
                Height = 30
            };
            b.Click += evt;
            Controls.Add(b);
            return b;
        }

        // ================= LOAD DATA =================
        void LoadData()
        {
            using (var c = Database.GetConnection())
            {
                var da = new SqlDataAdapter("SELECT * FROM Laptop", c);
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }

            if (dgv.Columns.Contains("MaLaptop"))
                dgv.Columns["MaLaptop"].Visible = false;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSteelBlue;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowTemplate.Height = 28;

            ResetForm();
        }

        // ================= GRID CLICK =================
        void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            currentId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["MaLaptop"].Value);
            txtTen.Text = dgv.Rows[e.RowIndex].Cells["TenLaptop"].Value.ToString();
            txtGia.Text = dgv.Rows[e.RowIndex].Cells["Gia"].Value.ToString();
            txtSL.Text = dgv.Rows[e.RowIndex].Cells["SoLuong"].Value.ToString();
            txtMaHang.Text = dgv.Rows[e.RowIndex].Cells["MaHang"].Value.ToString();

            LockInput(false);
        }

        // ================= VALIDATE =================
        bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Tên laptop không được để trống"); return false;
            }
            if (!decimal.TryParse(txtGia.Text, out _))
            {
                MessageBox.Show("Giá phải là số"); return false;
            }
            if (!int.TryParse(txtMaHang.Text, out _))
            {
                MessageBox.Show("Mã hãng phải là số"); return false;
            }
            return true;
        }

        // ================= CRUD =================
        void Them(object s, EventArgs e)
        {
            if (!ValidateInput()) return;

            using (var c = Database.GetConnection())
            {
                c.Open();
                var cmd = new SqlCommand(
                    @"INSERT INTO Laptop(TenLaptop,Gia,SoLuong,MaHang)
                      VALUES(@t,@g,0,@mh)", c);

                cmd.Parameters.AddWithValue("@t", txtTen.Text);
                cmd.Parameters.AddWithValue("@g", txtGia.Text);
                cmd.Parameters.AddWithValue("@mh", txtMaHang.Text);
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        void Sua(object s, EventArgs e)
        {
            if (currentId < 0 || !ValidateInput()) return;

            using (var c = Database.GetConnection())
            {
                c.Open();
                var cmd = new SqlCommand(
                    @"UPDATE Laptop 
                      SET TenLaptop=@t,Gia=@g,MaHang=@mh 
                      WHERE MaLaptop=@id", c);

                cmd.Parameters.AddWithValue("@id", currentId);
                cmd.Parameters.AddWithValue("@t", txtTen.Text);
                cmd.Parameters.AddWithValue("@g", txtGia.Text);
                cmd.Parameters.AddWithValue("@mh", txtMaHang.Text);
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        void Xoa(object s, EventArgs e)
        {
            if (currentId < 0) return;

            if (MessageBox.Show("Xóa laptop này?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            using (var c = Database.GetConnection())
            {
                c.Open();
                var cmd = new SqlCommand(
                    "DELETE FROM Laptop WHERE MaLaptop=@id", c);
                cmd.Parameters.AddWithValue("@id", currentId);
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        // ================= SEARCH / SORT =================
        void Tim(object s, EventArgs e)
        {
            using (var c = Database.GetConnection())
            {
                var da = new SqlDataAdapter(
                    "SELECT * FROM Laptop WHERE TenLaptop LIKE @kw", c);
                da.SelectCommand.Parameters.AddWithValue("@kw",
                    "%" + txtSearch.Text.Trim() + "%");
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        void SortGia(object s, EventArgs e)
        {
            dgv.Sort(dgv.Columns["Gia"],
                giaAsc ? System.ComponentModel.ListSortDirection.Ascending
                       : System.ComponentModel.ListSortDirection.Descending);
            giaAsc = !giaAsc;
        }

        void SortSL(object s, EventArgs e)
        {
            dgv.Sort(dgv.Columns["SoLuong"],
                slAsc ? System.ComponentModel.ListSortDirection.Ascending
                      : System.ComponentModel.ListSortDirection.Descending);
            slAsc = !slAsc;
        }

        // ================= EXPORT =================
        void ExportCSV(object s, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = "LaptopList.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            using (var sw = new System.IO.StreamWriter(sfd.FileName))
            {
                foreach (DataGridViewColumn col in dgv.Columns)
                    sw.Write(col.HeaderText + ",");

                sw.WriteLine();

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                        sw.Write(cell.Value + ",");

                    sw.WriteLine();
                }
            }
            MessageBox.Show("Xuất CSV thành công");
        }

        // ================= UTILS =================
        void ResetForm()
        {
            txtTen.Clear();
            txtGia.Clear();
            txtSL.Clear();
            txtMaHang.Clear();
            txtSearch.Clear();
            currentId = -1;
            LockInput(true);
        }

        void LockInput(bool lockInput)
        {
            txtTen.Enabled =
            txtGia.Enabled =
            txtMaHang.Enabled =
            !lockInput;
        }
    }
}
