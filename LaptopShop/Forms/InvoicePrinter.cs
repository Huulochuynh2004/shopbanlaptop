using iText.IO.Font;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace LaptopShop.Utils
{
    public static class InvoicePrinter
    {
        public static void PrintInvoice(
            int maHD,
            string tenKH,
            string dienThoai,
            DataTable cart,
            decimal tongTien,
            string payment)
        {
            try
            {
                string baseDir = Application.StartupPath;
                string pdfDir = Path.Combine(baseDir, "HoaDonPDF");
                Directory.CreateDirectory(pdfDir);

                string filePath = Path.Combine(pdfDir, $"HoaDon_{maHD}.pdf");

                string fontPath = Path.Combine(baseDir, "Assets", "Fonts", "Roboto-Regular.ttf");
                if (!File.Exists(fontPath))
                    throw new Exception("Không tìm thấy font Roboto!");

                using (PdfWriter writer = new PdfWriter(filePath))
                using (PdfDocument pdf = new PdfDocument(writer))
                using (Document doc = new Document(pdf))
                {
                    PdfFont font = PdfFontFactory.CreateFont(
                        fontPath, PdfEncodings.IDENTITY_H,
                        PdfFontFactory.EmbeddingStrategy.FORCE_EMBEDDED);

                    doc.Add(new Paragraph("LAPTOP SHOP")
                        .SetFont(font).SetFontSize(18)
                        .SetTextAlignment(TextAlignment.CENTER));

                    doc.Add(new Paragraph("HÓA ĐƠN BÁN HÀNG")
                        .SetFont(font).SetFontSize(14)
                        .SetTextAlignment(TextAlignment.CENTER));

                    doc.Add(new Paragraph($"Mã hóa đơn: {maHD}").SetFont(font));
                    doc.Add(new Paragraph($"Khách hàng: {tenKH}").SetFont(font));
                    doc.Add(new Paragraph($"Điện thoại: {dienThoai}").SetFont(font));
                    doc.Add(new Paragraph($"Thanh toán: {payment}").SetFont(font));
                    doc.Add(new Paragraph(" "));

                    Table table = new Table(4).UseAllAvailableWidth();
                    table.AddHeaderCell("Laptop");
                    table.AddHeaderCell("Số lượng");
                    table.AddHeaderCell("Đơn giá");
                    table.AddHeaderCell("Thành tiền");

                    foreach (DataRow r in cart.Rows)
                    {
                        table.AddCell(r["TenLaptop"].ToString());
                        table.AddCell(r["SoLuong"].ToString());
                        table.AddCell($"{(decimal)r["DonGia"]:N0} đ");
                        table.AddCell($"{(decimal)r["ThanhTien"]:N0} đ");
                    }

                    doc.Add(table);

                    doc.Add(new Paragraph($"TỔNG THANH TOÁN: {tongTien:N0} đ")
                        .SetFont(font)
                        .SetFontSize(13)
                        .SetTextAlignment(TextAlignment.RIGHT));
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PDF ERROR");
            }
        }
    }
}
