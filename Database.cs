using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp6.Database
{
    public class ReceiptGenerator
    {
        // แก้ไขให้รับพารามิเตอร์ตามที่ Form1 ส่งมา (customer, product, brand, price, path)
        public void CreateReceipt(string customer, string product, TextBox brandCtrl, TextBox priceCtrl, string filePath)
        {
            try
            {
                // ดึงค่าจาก TextBox ที่ส่งมาเป็น Object
                string brandName = brandCtrl.Text.Trim();
                string priceValue = priceCtrl.Text.Trim();

                using (iText.Kernel.Pdf.PdfWriter writer = new iText.Kernel.Pdf.PdfWriter(filePath))
                {
                    using (iText.Kernel.Pdf.PdfDocument pdf = new iText.Kernel.Pdf.PdfDocument(writer))
                    {
                        iText.Layout.Document document = new iText.Layout.Document(pdf);

                        // 1. หัวข้อใบเสร็จ
                        iText.Layout.Element.Paragraph header = new iText.Layout.Element.Paragraph("CAR CARE RECEIPT")
                            .SetTextAlignment(TextAlignment.CENTER)
                            .SetFontSize(20)
                            .SetFont(iText.Kernel.Font.PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD));
                        document.Add(header);

                        // 2. เส้นคั่น
                        document.Add(new iText.Layout.Element.Paragraph("------------------------------------------------------------------")
                            .SetTextAlignment(TextAlignment.CENTER));

                        // 3. รายละเอียดข้อมูล
                        document.Add(new iText.Layout.Element.Paragraph($"Date: {DateTime.Now:dd/MM/yyyy HH:mm:ss}"));
                        document.Add(new iText.Layout.Element.Paragraph($"Customer Name: {customer}"));
                        document.Add(new iText.Layout.Element.Paragraph($"Product: {product}"));
                        document.Add(new iText.Layout.Element.Paragraph($"Brand: {brandName}"));

                        document.Add(new iText.Layout.Element.Paragraph("\n")); // เว้นบรรทัด

                        // 4. ส่วนราคา (ทำให้เด่นขึ้น)
                        iText.Layout.Element.Paragraph pricePara = new iText.Layout.Element.Paragraph($"TOTAL PRICE: {priceValue} THB")
                            .SetTextAlignment(TextAlignment.RIGHT)
                            .SetFontSize(16)
                            .SetFont(iText.Kernel.Font.PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD));
                        document.Add(pricePara);

                        // 5. ท้ายใบเสร็จ
                        document.Add(new iText.Layout.Element.Paragraph("\n\n"));
                        document.Add(new iText.Layout.Element.Paragraph("Thank you for using our service!")
                            .SetTextAlignment(TextAlignment.CENTER)
                            .SetFont(iText.Kernel.Font.PdfFontFactory.CreateFont(StandardFonts.HELVETICA_OBLIQUE)));

                        document.Close();
                    }
                }

                MessageBox.Show("สร้างใบเสร็จ PDF สำเร็จแล้ว!", "สำเร็จ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"เกิดข้อผิดพลาดในการสร้าง PDF: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}