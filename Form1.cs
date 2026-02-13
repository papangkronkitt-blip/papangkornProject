using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp6.Database;

namespace WinFormsApp6
{
    public partial class Form1 : Form
    {
        private readonly string connString = "Data Source=db/database.db;Version=3;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                CheckAndCreateDatabase();
                LoadUserData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error โหลดฟอร์ม: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CheckAndCreateDatabase()
        {
            try
            {
                const string dbPath = "db/database.db";
                Directory.CreateDirectory(Path.GetDirectoryName(dbPath) ?? string.Empty);

                if (!File.Exists(dbPath))
                {
                    SQLiteConnection.CreateFile(dbPath);
                    using var conn = new SQLiteConnection(connString);
                    conn.Open();

                    const string createTableSQL = @"
                        CREATE TABLE users (
                            carid INTEGER PRIMARY KEY AUTOINCREMENT,
                            productname TEXT NOT NULL,
                            brand TEXT NOT NULL,
                            price INTEGER NOT NULL
                        );";

                    // แก้ไขเครื่องหมาย ' ที่ตกหล่นใน SQL
                    const string sampleDataSQL = @"
                        INSERT INTO users (productname, brand, price) VALUES
                        ('Model S', 'Tesla', 79999),
                        ('Model 3', 'Tesla', 39999),
                        ('Mustang', 'Ford', 55999);";

                    using var cmd = new SQLiteCommand(createTableSQL, conn);
                    cmd.ExecuteNonQuery();

                    using var cmd2 = new SQLiteCommand(sampleDataSQL, conn);
                    cmd2.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error สร้างฐานข้อมูล: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddData_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(productname.Text) || string.IsNullOrWhiteSpace(brand.Text))
            {
                MessageBox.Show("กรุณากรอก productname และ brand", "ข้อมูลไม่ครบ",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try // เพิ่ม try ที่หายไป
            {
                // แก้ไข Syntax SQL: เอาคำว่า users หลัง VALUES ออก
                const string addSQL = "INSERT INTO users (productname, brand, price) VALUES (@productname, @brand, @price)";

                using var conn = new SQLiteConnection(connString);
                conn.Open();
                using var cmd = new SQLiteCommand(addSQL, conn);

                cmd.Parameters.AddWithValue("@productname", productname.Text.Trim());
                cmd.Parameters.AddWithValue("@brand", brand.Text.Trim());
                cmd.Parameters.AddWithValue("@price", price.Text.Trim()); // เพิ่ม @ ให้ชื่อ parameter ตรงกัน

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("เพิ่มข้อมูลเรียบร้อย", "สำเร็จ",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Clear();
                    LoadUserData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error เพิ่มข้อมูล: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Clear()
        {
            productname.Clear();
            brand.Clear();
            price.Clear();
            productname.Focus();
        }

        private void LoadUserData()
        {
            try
            {
                const string loadSQL = "SELECT * FROM users ORDER BY carid";
                using var conn = new SQLiteConnection(connString);
                using var adapter = new SQLiteDataAdapter(loadSQL, conn);

                var table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;

                HideSensitiveColumns();
                dataGridView1.RowHeadersVisible = false;
                AutoSizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error โหลดข้อมูล: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HideSensitiveColumns()
        {
            if (dataGridView1.Columns["brand"] != null)
                dataGridView1.Columns["brand"].Visible = false;
            if (dataGridView1.Columns["carid"] != null)
                dataGridView1.Columns["carid"].Visible = false;
        }

        private void AutoSizeColumns()
        {
            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var row = dataGridView1.Rows[e.RowIndex];
                productname.Text = row.Cells["productname"].Value?.ToString() ?? "";
                brand.Text = row.Cells["brand"].Value?.ToString() ?? "";
                price.Text = row.Cells["price"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error คลิกตาราง: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Remove_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("กรุณาเลือกแถวที่ต้องการลบ", "เลือกข้อมูล",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show("คุณแน่ใจหรือไม่ที่จะลบข้อมูลนี้?",
                    "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes) return;

                int carId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["carid"].Value);
                const string deleteSQL = "DELETE FROM users WHERE carid = @carid";

                using var conn = new SQLiteConnection(connString);
                conn.Open();
                using var cmd = new SQLiteCommand(deleteSQL, conn);
                cmd.Parameters.AddWithValue("@carid", carId); // เปลี่ยนชื่อ parameter ให้ตรงกับ SQL

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("ลบข้อมูลเรียบร้อย", "สำเร็จ",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Clear();
                    LoadUserData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error ลบข้อมูล: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PDF_Click(object sender, EventArgs e)
        {
            // Validation ข้อมูล
            if (string.IsNullOrWhiteSpace(productname.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อลูกค้า", "แจ้งเตือน",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                productname.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(brand.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อสินค้า", "แจ้งเตือน",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                brand.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(price.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อสินค้า", "แจ้งเตือน",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                price.Focus();
                return;
            }

            // สร้าง SaveFileDialog
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "PDF Files|*.pdf";
            saveDialog.Title = "บันทึกใบเสร็จ";
            saveDialog.FileName = $"Receipt_{DateTime.Now:yyyyMMddHHmmss}.pdf";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                // ข้อมูลจาก TextBox
                string customerName = productname.Text.Trim();
                string productName = brand.Text.Trim();

                // สร้าง PDF
                ReceiptGenerator generator = new ReceiptGenerator();
                generator.CreateReceipt(customerName, productName, brand, price, saveDialog.FileName);

                // เปิดไฟล์ PDF (รอให้สร้างเสร็จก่อน)
                System.Threading.Thread.Sleep(1000); // รอ 1 วินาที
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = saveDialog.FileName,
                        UseShellExecute = true
                    });
                }
                catch
                {
                    // ถ้าเปิดไม่ได้ ไม่แสดง error
                }
            }
        }
    }
}