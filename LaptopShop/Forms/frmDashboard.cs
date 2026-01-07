using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using LaptopShop.Data;

namespace LaptopShop.Forms
{
    public class frmDashboard : Form
    {
        Timer refreshTimer = new Timer();

        public frmDashboard()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);

            BuildUI();

            // 🔄 Refresh mỗi 5 giây (giống phần mềm thật)
            refreshTimer.Interval = 5000;
            refreshTimer.Tick += (s, e) =>
            {
                Controls.Clear();
                BuildUI();
            };
            refreshTimer.Start();
        }

        // ================= BUILD UI =================
        void BuildUI()
        {
            Controls.Add(CreateCard(
                "💻 TỔNG LAPTOP",
                GetValue("SELECT COUNT(*) FROM Laptop"),
                "Sản phẩm đang kinh doanh",
                30));

            Controls.Add(CreateCard(
                "🧾 HÓA ĐƠN",
                GetValue("SELECT COUNT(*) FROM HoaDon"),
                "Tổng số hóa đơn",
                280));

            Controls.Add(CreateCard(
                "💰 DOANH THU",
                FormatVND(GetValue("SELECT ISNULL(SUM(TongTien),0) FROM HoaDon")),
                "Doanh thu hệ thống",
                530));

            Controls.Add(CreateWarningCard(
                "⚠️ SẮP HẾT HÀNG",
                GetValue("SELECT COUNT(*) FROM Laptop WHERE SoLuong < 5"),
                "Laptop tồn kho < 5",
                780));

            Controls.Add(CreateChart());
        }

        // ================= CARD =================
        Panel CreateCard(string title, string value, string sub, int x)
        {
            Panel p = new Panel()
            {
                Left = x,
                Top = 30,
                Width = 220,
                Height = 130,
                BackColor = Color.White
            };

            p.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(
                    new Pen(Color.Gainsboro),
                    new Rectangle(0, 0, p.Width - 1, p.Height - 1));
            };

            Label lblTitle = new Label()
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 40,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblValue = new Label()
            {
                Text = value,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(13, 110, 253),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblSub = new Label()
            {
                Text = sub,
                Dock = DockStyle.Bottom,
                Height = 28,
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            p.Controls.Add(lblValue);
            p.Controls.Add(lblSub);
            p.Controls.Add(lblTitle);
            return p;
        }

        // ================= WARNING CARD =================
        Panel CreateWarningCard(string title, string value, string sub, int x)
        {
            Panel p = CreateCard(title, value, sub, x);

            foreach (Control c in p.Controls)
            {
                if (c is Label lbl && lbl.Dock == DockStyle.Fill)
                    lbl.ForeColor = Color.DarkRed;
            }

            p.BackColor = Color.MistyRose;
            return p;
        }

        // ================= CHART =================
        Control CreateChart()
        {
            Chart chart = new Chart()
            {
                Left = 30,
                Top = 190,
                Width = 980,
                Height = 420,
                BackColor = Color.White
            };

            ChartArea area = new ChartArea();
            area.AxisX.Title = "Tháng";
            area.AxisY.Title = "Doanh thu (VND)";
            area.AxisY.LabelStyle.Format = "###,###,###";
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;

            chart.ChartAreas.Add(area);

            Series s = new Series()
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(13, 110, 253),
                IsValueShownAsLabel = true,
                LabelFormat = "###,###,###"
            };

            using (var c = Database.GetConnection())
            {
                c.Open();
                var cmd = new SqlCommand(@"
                    SELECT MONTH(NgayLap) Thang, SUM(TongTien) Tong
                    FROM HoaDon
                    GROUP BY MONTH(NgayLap)
                    ORDER BY Thang", c);

                var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    s.Points.AddXY("Tháng " + rd["Thang"], rd["Tong"]);
                }
            }

            chart.Series.Add(s);
            return chart;
        }

        // ================= HELPER =================
        string GetValue(string sql)
        {
            using (var c = Database.GetConnection())
            {
                c.Open();
                return new SqlCommand(sql, c).ExecuteScalar().ToString();
            }
        }

        string FormatVND(string value)
        {
            return Convert.ToDecimal(value)
                .ToString("c0", CultureInfo.GetCultureInfo("vi-VN"));
        }
    }
}
