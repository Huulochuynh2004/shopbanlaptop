using System;
using System.Drawing;
using System.Windows.Forms;

namespace LaptopShop.Forms
{
    public class frmMain : Form
    {
        string role;

        Panel panelMenu, panelHeader, panelContent;
        Panel panelIndicator;
        Button btnDashboard, btnLaptop, btnHoaDon, btnTonKho;
        Label lblTitle, lblUser;

        Button currentBtn;

        public frmMain(string userRole)
        {
            role = userRole;

            Text = "Laptop Shop Management";
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 10);

            InitHeader();
            InitMenu();
            InitContent();

            Controls.Add(panelContent);
            Controls.Add(panelMenu);
            Controls.Add(panelHeader);

            ActivateButton(btnDashboard);
            LoadForm(new frmDashboard());
        }

        // ================= HEADER =================
        void InitHeader()
        {
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(13, 110, 253)
            };

            lblTitle = new Label
            {
                Text = "LAPTOP SHOP",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Left,
                Width = 400,
                Padding = new Padding(20, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblUser = new Label
            {
                Text = "Role: " + role,
                ForeColor = Color.White,
                Dock = DockStyle.Right,
                Width = 200,
                TextAlign = ContentAlignment.MiddleCenter
            };

            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblUser);
        }

        // ================= MENU =================
        void InitMenu()
        {
            panelMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(33, 37, 41)
            };

            panelIndicator = new Panel
            {
                Width = 5,
                Height = 55,
                BackColor = Color.FromArgb(13, 110, 253),
                Visible = false
            };
            panelMenu.Controls.Add(panelIndicator);

            btnDashboard = CreateMenuButton("📊 Dashboard");
            btnLaptop = CreateMenuButton("💻 Quản lý Laptop");
            btnHoaDon = CreateMenuButton("🧾 Hóa đơn");
            btnTonKho = CreateMenuButton("📦 Tồn kho");

            btnDashboard.Click += (s, e) =>
            {
                ActivateButton(btnDashboard);
                LoadForm(new frmDashboard());
            };

            btnLaptop.Click += (s, e) =>
            {
                ActivateButton(btnLaptop);
                LoadForm(new frmLaptop(role)); // role truyền xuống
            };

            btnHoaDon.Click += (s, e) =>
            {
                ActivateButton(btnHoaDon);
                LoadForm(new frmHoaDon());
            };

            btnTonKho.Click += (s, e) =>
            {
                ActivateButton(btnTonKho);
                LoadForm(new frmTonKho()); // chỉ xem với Staff
            };

            panelMenu.Controls.Add(btnTonKho);
            panelMenu.Controls.Add(btnHoaDon);
            panelMenu.Controls.Add(btnLaptop);
            panelMenu.Controls.Add(btnDashboard);

            // ✅ PHÂN QUYỀN CHUẨN
            // Staff ĐƯỢC XEM Laptop + Tồn kho
            // Chặn thao tác ở frmLaptop & frmTonKho
            // 👉 KHÔNG ẨN NÚT NỮA
        }

        // ================= CONTENT =================
        void InitContent()
        {
            panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke,
                AutoScroll = false
            };
        }

        // ================= HELPER =================
        Button CreateMenuButton(string text)
        {
            Button b = new Button
            {
                Text = "   " + text,
                Dock = DockStyle.Top,
                Height = 55,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(33, 37, 41),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            };

            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 58, 64);
            return b;
        }

        void ActivateButton(Button btn)
        {
            if (currentBtn != null)
                currentBtn.BackColor = Color.FromArgb(33, 37, 41);

            currentBtn = btn;
            currentBtn.BackColor = Color.FromArgb(52, 58, 64);

            panelIndicator.Visible = true;
            panelIndicator.Height = btn.Height;
            panelIndicator.Top = btn.Top;
            panelIndicator.BringToFront();
        }

        // ================= LOAD FORM =================
        void LoadForm(Form f)
        {
            panelContent.SuspendLayout();
            panelContent.Controls.Clear();

            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            panelContent.Controls.Add(f);
            f.Show();

            panelContent.ResumeLayout();
        }
    }
}
