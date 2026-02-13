# Car-Dealer-System
# ชื่อโปรเจค

 [ระบบร้านขายรถยนต์]!

## คำอธิบาย

[โปรแกรมนี้ถูกออกแบบมาเพื่อช่วยให้ผู้ประกอบการคาร์แคร์สามารถจัดการข้อมูลสินค้า (ชื่อสินค้า, แบรนด์, ราคา) ได้อย่างรวดเร็ว พร้อมระบบแสดงผลรายการสินค้าและฟังก์ชันการออกใบเสร็จในรูปแบบไฟล์ PDF เพื่อความสะดวกในการทำงาน]

## ความต้องการระบบ

- [NET Framework 4.8 หรือ .NET 6.0/8.0 (ตามที่โปรเจกต์ระบุ)

Visual Studio 2022/2026

Library สำหรับออก PDF เช่น iTextSharp หรือ QuestPDF

ระบบปฏิบัติการ Windows 10 ขึ้นไป]

## วิธีการติดตั้ง

1. Clone Project: ดาวน์โหลดหรือ Clone โปรเจกต์นี้ลงเครื่อง

Open Solution: เปิดไฟล์ .sln ด้วย Visual Studio

Restore Packages: คลิกขวาที่ Solution แล้วเลือก "Restore NuGet Packages" เพื่อติดตั้ง Library ที่จำเป็น

Build: กด F5 หรือปุ่ม Start เพื่อรันโปรแกรม

## วิธีการใช้งาน

1. กรอกข้อมูลสินค้า: ใส่ชื่อสินค้า, แบรนด์ และราคา ในช่อง "ข้อมูลสินค้า"

2.เพิ่มข้อมูล: คลิกปุ่ม "เพิ่มข้อมูล" เพื่อนำข้อมูลไปแสดงผลในตารางด้านขวา

3.ลบข้อมูล: หากใส่ผิด สามารถเลือกรายการแล้วคลิกปุ่ม "ลบสินค้า"

4.ออกใบเสร็จ: เมื่อตรวจสอบความถูกต้องแล้ว คลิกปุ่ม "สร้างใบเสร็จ PDF" เพื่อบันทึกไฟล์

## ตัวอย่าง

[// ตัวอย่างโค้ดเบื้องต้นในการดึงค่าจาก TextBox
string productName = txtProductName.Text;
string brand = txtBrand.Text;
double price = double.Parse(txtPrice.Text);

// การแสดงผลบน DataGridView
dataGridView1.Rows.Add(productName, brand, price);]

## รูปแบบไฟล์ที่รองรับ

.pdf (สำหรับใบเสร็จรับเงิน)

.json / .csv (สำหรับฐานข้อมูลสินค้า - ถ้ามี)

## การเชื่อมต่อ

อีเมล: [อีเมลของคุณ@example.com]

GitHub: [ลิงก์ GitHub ของคุณ]

## ผู้เขียน

[นางสาวกนกวรรณ มงคุณ เลขที่11 เขียนREADME]
[นายวัชรินทร์ แย้มมนัส เลขที่15 ทำหน้า Design]
[นายปภังกร กิตติศรีนุ่ม เลขที่28 เขียนCode/Designเล็กน้อย]

GitHub: [link-to-your-github]


## เทคโนโลยีและเครื่องมือที่แนะนำพัฒนาโปรแกรม
 C# (.NET 10+)
 Visual Studio 2026
 SQLite
 iTextSharp, PdfSharp, หรือ QuestPDF

 ## สร้าง Diagram
Draw.io (Diagrams.net)

##จัดการ Source Code
Git + GitHub/GitLab (สำหรับทำงานกลุ่ม)
README.md เขียนด้วย Markdown
