namespace WinFormsApp6
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            productname = new TextBox();
            brand = new TextBox();
            AddData = new Button();
            Remove = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            price = new TextBox();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            PDF = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(productname);
            groupBox1.Controls.Add(brand);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(price);
            groupBox1.Controls.Add(AddData);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(Remove);
            groupBox1.Location = new Point(25, 71);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(301, 204);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "ข้อมูลสินค้า";
            // 
            // productname
            // 
            productname.Location = new Point(134, 35);
            productname.Name = "productname";
            productname.Size = new Size(100, 23);
            productname.TabIndex = 25;
            // 
            // brand
            // 
            brand.Location = new Point(134, 63);
            brand.Name = "brand";
            brand.Size = new Size(100, 23);
            brand.TabIndex = 24;
            // 
            // AddData
            // 
            AddData.Location = new Point(192, 145);
            AddData.Name = "AddData";
            AddData.Size = new Size(75, 23);
            AddData.TabIndex = 21;
            AddData.Text = "เพิ่มข้อมูล";
            AddData.UseVisualStyleBackColor = true;
            AddData.Click += AddData_Click;
            // 
            // Remove
            // 
            Remove.Location = new Point(27, 145);
            Remove.Name = "Remove";
            Remove.Size = new Size(66, 23);
            Remove.TabIndex = 19;
            Remove.Text = "ลบสินค้า";
            Remove.UseVisualStyleBackColor = true;
            Remove.Click += Remove_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 92);
            label4.Name = "label4";
            label4.Size = new Size(29, 15);
            label4.TabIndex = 5;
            label4.Text = "ราคา";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 63);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 4;
            label3.Text = "แบรนด์";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 34);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 3;
            label2.Text = "ชื่อสินค้า";
            // 
            // price
            // 
            price.Location = new Point(134, 92);
            price.Name = "price";
            price.Size = new Size(100, 23);
            price.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(25, 9);
            label1.Name = "label1";
            label1.Size = new Size(113, 37);
            label1.TabIndex = 3;
            label1.Text = "Car care";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(350, 58);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(413, 331);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // PDF
            // 
            PDF.Font = new Font("Segoe UI", 15F);
            PDF.Location = new Point(456, 407);
            PDF.Name = "PDF";
            PDF.Size = new Size(198, 55);
            PDF.TabIndex = 4;
            PDF.Text = "สร้างใบเสร็จ PDF";
            PDF.UseVisualStyleBackColor = true;
            PDF.Click += PDF_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(816, 514);
            Controls.Add(PDF);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox1;
        private Label label1;
        private TextBox price;
        private TextBox productname;
        private Label label2;
        private Label label4;
        private Label label3;
        private ComboBox comboBox1;
        private Button clear;
        private Button Remove;
        private DataGridView dataGridView1;
        private Button AddData;
        private Button PDF;
        private TextBox brand;
    }
}
